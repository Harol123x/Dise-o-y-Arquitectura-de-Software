using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace TaitaDiscoteca.Models;

public class DetalleVenta
{
    [Key]
    public int IdDetalleVenta { get; set; }

    public int IdVenta { get; set; }

    public int IdProducto { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }

    /// <summary>Precio del producto en el momento de la venta.</summary>
    public decimal PrecioUnitario { get; set; }

    [ValidateNever]
    public Venta? Venta { get; set; }

    [ValidateNever]
    public Producto? Producto { get; set; }

    [NotMapped]
    public decimal Subtotal => Cantidad * PrecioUnitario;
}
