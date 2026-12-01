using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TaitaDiscoteca.Models;

public class Venta
{
    [Key]
    public int IdVenta { get; set; }

    public DateTime FechaVenta { get; set; }

    [Range(0.01, 99999999.99, ErrorMessage = "El total debe ser mayor que cero.")]
    public decimal Total { get; set; }

    [Required, StringLength(30)]
    [Display(Name = "Método de Pago")]
    public string MetodoPago { get; set; } = string.Empty;

    public int IdUsuario { get; set; }

    [ValidateNever]
    public Usuario? Usuario { get; set; }

    [ValidateNever]
    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();

    /// <summary>Código visible, p. ej. #V-00045.</summary>
    [NotMapped]
    public string Codigo => $"#V-{IdVenta:D5}";

    [NotMapped]
    public int Unidades => Detalles.Sum(d => d.Cantidad);

    /// <summary>Ej.: "2 Cerveza Heineken, 1 Red Bull".</summary>
    [NotMapped]
    public string Resumen => string.Join(", ", Detalles.Select(d => $"{d.Cantidad} {d.Producto?.Nombre}"));
}
