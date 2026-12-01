using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaitaDiscoteca.Constants;
using TaitaDiscoteca.Data;
using TaitaDiscoteca.Models;
using TaitaDiscoteca.Services;
using TaitaDiscoteca.ViewModels;

namespace TaitaDiscoteca.Controllers;

/// <summary>Solo el Administrador gestiona usuarios.</summary>
[Authorize(Roles = RolNombres.Administrador)]
public class UsuariosController : Controller
{
    private readonly TaitaDbContext _db;
    private readonly IPasswordService _passwords;

    public UsuariosController(TaitaDbContext db, IPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    public async Task<IActionResult> Index() =>
        View(await ConstruirAsync(new UsuarioForm()));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromForm(Name = "Form")] UsuarioForm form)
    {
        form.Nombre = (form.Nombre ?? string.Empty).Trim();
        form.Correo = (form.Correo ?? string.Empty).Trim().ToLowerInvariant();

        if (ModelState.IsValid)
        {
            if (!form.Password.Any(char.IsLetter) || !form.Password.Any(char.IsDigit))
                ModelState.AddModelError("Form.Password", "La contraseña debe combinar letras y números.");

            if (await _db.Usuarios.AnyAsync(u => u.Correo == form.Correo))
                ModelState.AddModelError("Form.Correo", "Ya existe un usuario con ese correo.");

            if (!await _db.Roles.AnyAsync(r => r.IdRol == form.IdRol))
                ModelState.AddModelError("Form.IdRol", "El rol seleccionado no existe.");
        }

        if (!ModelState.IsValid)
            return View("Index", await ConstruirAsync(form));

        _db.Usuarios.Add(new Usuario
        {
            Nombre = form.Nombre,
            Correo = form.Correo,
            PasswordHash = _passwords.Hash(form.Password),
            IdRol = form.IdRol,
            Estado = true,
            FechaRegistro = DateTime.Now
        });
        await _db.SaveChangesAsync();

        TempData["Mensaje"] = $"Usuario \"{form.Nombre}\" registrado correctamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CambiarEstado(int id)
    {
        var usuario = await _db.Usuarios.FindAsync(id);
        if (usuario is null) return NotFound();

        if (usuario.IdUsuario.ToString() == User.FindFirstValue(ClaimTypes.NameIdentifier))
        {
            TempData["Error"] = "No puedes desactivar tu propia cuenta.";
            return RedirectToAction(nameof(Index));
        }

        usuario.Estado = !usuario.Estado;
        await _db.SaveChangesAsync();

        TempData["Mensaje"] = usuario.Estado
            ? $"Usuario \"{usuario.Nombre}\" activado."
            : $"Usuario \"{usuario.Nombre}\" desactivado: ya no puede iniciar sesión.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<UsuariosViewModel> ConstruirAsync(UsuarioForm form)
    {
        var roles = await _db.Roles.AsNoTracking().OrderBy(r => r.IdRol).ToListAsync();
        return new UsuariosViewModel
        {
            Form = form,
            Roles = new SelectList(roles, nameof(Rol.IdRol), nameof(Rol.Nombre), form.IdRol),
            Usuarios = await _db.Usuarios
                .Include(u => u.Rol)
                .AsNoTracking()
                .OrderBy(u => u.IdUsuario)
                .ToListAsync()
        };
    }
}
