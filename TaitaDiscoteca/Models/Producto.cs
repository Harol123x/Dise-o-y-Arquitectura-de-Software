using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using TaitaDiscoteca.Constants;

namespace TaitaDiscoteca.Models;

public class Producto
{
    [Key]
    public int IdProducto { get; set; }

    [Required(ErrorMessage = "El nombre del producto es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres.")]
    [Display(Name = "Nombre del Producto")]
    public string Nombre { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Debe seleccionar una categoría.")]
    [Display(Name = "Categoría")]
    public int IdCategoria { get; set; }

    [Range(0.01, 99999999.99, ErrorMessage = "El precio debe ser mayor que cero.")]
    [Display(Name = "Precio de Venta (S/)")]
    public decimal Precio { get; set; }

    /// <summary>
    /// [ConcurrencyCheck]: si dos ventas simultáneas modifican el mismo stock, la segunda falla
    /// con DbUpdateConcurrencyException en lugar de vender unidades que ya no existen.
    /// </summary>
    [ConcurrencyCheck]
    [Range(0, 1000000, ErrorMessage = "El stock no puede ser negativo.")]
    [Display(Name = "Stock Inicial")]
    public int Stock { get; set; }

    public bool Estado { get; set; } = true;

    [Display(Name = "Fecha de registro")]
    public DateTime FechaRegistro { get; set; }

    [ValidateNever]
    public Categoria? Categoria { get; set; }

    [ValidateNever]
    public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();

    /// <summary>Texto de la columna "Estado" del inventario.</summary>
    [NotMapped]
    public string EstadoInventario =>
        !Estado ? "Inactivo"
        : Stock <= 0 ? "Agotado"
        : Stock <= Inventario.StockBajo ? "Stock bajo"
        : "Activo";

    /// <summary>Clase CSS de la etiqueta de estado (ver site.css).</summary>
    [NotMapped]
    public string EstadoCss => EstadoInventario switch
    {
        "Activo" => "ok",
        "Stock bajo" => "warn",
        "Agotado" => "danger",
        _ => "muted"
    };
}
