using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaitaDiscoteca.Constants;
using TaitaDiscoteca.Data;
using TaitaDiscoteca.Models;
using TaitaDiscoteca.Services;
using TaitaDiscoteca.ViewModels;

namespace TaitaDiscoteca.Controllers;

public class VentasController : Controller
{
    private readonly TaitaDbContext _db;

    public VentasController(TaitaDbContext db) => _db = db;

    public async Task<IActionResult> Index() =>
        View(await ConstruirAsync(new VentaForm()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm(Name = "Form")] VentaForm form)
    {
        if (!MetodoPago.Todos.Contains(form.MetodoPago))
            ModelState.AddModelError("Form.MetodoPago", "El método de pago no es válido.");

        ResultadoDetalle? resultado = null;
        if (ModelState.IsValid)
        {
            // Productos con seguimiento (tracking): al registrar la venta se descuenta su stock.
            var catalogo = await _db.Productos.Where(p => p.Estado).ToListAsync();
            resultado = DetalleVentaParser.Parse(form.Detalle, catalogo);
            foreach (var error in resultado.Errores)
                ModelState.AddModelError("Form.Detalle", error);
        }

        if (!ModelState.IsValid)
            return View("Index", await ConstruirAsync(form));

        var lineas = resultado!.Lineas;
        var venta = new Venta
        {
            FechaVenta = DateTime.Now,
            // Si el Total se deja vacío, se calcula con los precios del inventario.
            Total = form.Total ?? lineas.Sum(l => l.Producto.Precio * l.Cantidad),
            MetodoPago = form.MetodoPago,
            IdUsuario = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)
        };

        foreach (var l in lineas)
        {
            venta.Detalles.Add(new DetalleVenta
            {
                IdProducto = l.Producto.IdProducto,
                Cantidad = l.Cantidad,
                PrecioUnitario = l.Producto.Precio
            });
            l.Producto.Stock -= l.Cantidad;
        }

        _db.Ventas.Add(venta);
        try
        {
            await _db.SaveChangesAsync();   // venta + detalle + descuento de stock en una sola transacción
        }
        catch (DbUpdateConcurrencyException)
        {
            TempData["Error"] = "El stock cambió mientras registrabas la venta. Revisa el inventario e inténtalo de nuevo.";
            return RedirectToAction(nameof(Index));
        }

        TempData["Mensaje"] = $"Venta {venta.Codigo} registrada correctamente.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<VentasViewModel> ConstruirAsync(VentaForm form) => new()
    {
        Form = form,
        MetodosPago = new SelectList(MetodoPago.Todos, form.MetodoPago),
        Historial = await _db.Ventas
            .Include(v => v.Detalles).ThenInclude(d => d.Producto)
            .AsNoTracking()
            .OrderByDescending(v => v.FechaVenta)
            .Take(50)
            .ToListAsync()
    };
}
