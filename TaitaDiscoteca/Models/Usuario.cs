using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TaitaDiscoteca.Models;

public class Usuario
{
    [Key]
    public int IdUsuario { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Nombre completo")]
    public string Nombre { get; set; } = string.Empty;

    [Required, StringLength(100), EmailAddress]
    [Display(Name = "Correo electrónico")]
    public string Correo { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string PasswordHash { get; set; } = string.Empty;

    [Display(Name = "Rol")]
    public int IdRol { get; set; }

    public bool Estado { get; set; } = true;

    [Display(Name = "Fecha de registro")]
    public DateTime FechaRegistro { get; set; }

    [ValidateNever]
    public Rol? Rol { get; set; }

    [ValidateNever]
    public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
}
