using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaitaDiscoteca.Data;
using TaitaDiscoteca.Models;
using TaitaDiscoteca.ViewModels;

namespace TaitaDiscoteca.Controllers;

public class ProductosController : Controller
{
    private readonly TaitaDbContext _db;

    public ProductosController(TaitaDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await ConstruirAsync(new Producto()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        [Bind("Nombre,IdCategoria,Precio,Stock", Prefix = "Form")] Producto producto)
    {
        producto.Nombre = (producto.Nombre ?? string.Empty).Trim();

        if (ModelState.IsValid)
        {
            if (await _db.Productos.AnyAsync(p => p.Nombre == producto.Nombre))
                ModelState.AddModelError("Form.Nombre", "Ya existe un producto con ese nombre.");

            if (!await _db.Categorias.AnyAsync(c => c.IdCategoria == producto.IdCategoria))
                ModelState.AddModelError("Form.IdCategoria", "La categoría seleccionada no existe.");
        }

        if (!ModelState.IsValid)
            return View("Index", await ConstruirAsync(producto));

        producto.Estado = true;
        producto.FechaRegistro = DateTime.Now;
        _db.Add(producto);
        await _db.SaveChangesAsync();

        TempData["Mensaje"] = $"Producto \"{producto.Nombre}\" registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<ProductosViewModel> ConstruirAsync(Producto form)
    {
        var categorias = await _db.Categorias.AsNoTracking().OrderBy(c => c.IdCategoria).ToListAsync();
        return new ProductosViewModel
        {
            Form = form,
            Categorias = new SelectList(categorias, nameof(Categoria.IdCategoria), nameof(Categoria.Nombre), form.IdCategoria),
            Productos = await _db.Productos
                .Include(p => p.Categoria)
                .AsNoTracking()
                .OrderBy(p => p.IdProducto)
                .ToListAsync()
        };
    }
}
