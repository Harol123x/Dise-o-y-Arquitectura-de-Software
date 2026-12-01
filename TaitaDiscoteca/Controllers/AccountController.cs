using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaitaDiscoteca.Data;
using TaitaDiscoteca.Services;
using TaitaDiscoteca.ViewModels;

namespace TaitaDiscoteca.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    // Hash válido de relleno: se verifica aunque el correo no exista para que la respuesta
    // tarde lo mismo y no se pueda averiguar qué correos están registrados.
    private const string HashRelleno =
        "PBKDF2-SHA256$600000$UooYBlnC4BVS9fMb2JeGXg==$s0VdjCBpQ++UwfpraLjQv/U0+n3OjoYg8Oe29nb1f9k=";

    private readonly TaitaDbContext _db;
    private readonly IPasswordService _passwords;

    public AccountController(TaitaDbContext db, IPasswordService passwords)
    {
        _db = db;
        _passwords = passwords;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
            return RedirectToAction("Index", "Home");

        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);

        var correo = model.Correo.Trim();
        var usuario = await _db.Usuarios
            .Include(u => u.Rol)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Correo == correo);

        var passwordOk = _passwords.Verify(model.Password, usuario?.PasswordHash ?? HashRelleno);
        if (usuario is null || !usuario.Estado || !passwordOk)
        {
            // Mismo mensaje para correo inexistente, contraseña incorrecta o cuenta inactiva.
            ModelState.AddModelError(string.Empty, "Correo o contraseña incorrectos.");
            return View(model);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimTypes.Name, usuario.Nombre),
            new(ClaimTypes.Email, usuario.Correo),
            new(ClaimTypes.Role, usuario.Rol!.Nombre)
        };
        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = model.Recordarme,   // "Recordarme": la cookie sobrevive al cerrar el navegador
                ExpiresUtc = model.Recordarme ? DateTimeOffset.UtcNow.AddDays(14) : null
            });

        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            return LocalRedirect(returnUrl);

        return RedirectToAction("Index", "Home");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    public IActionResult Recuperar() => View();

    [HttpGet]
    public IActionResult AccesoDenegado() => View();
}
