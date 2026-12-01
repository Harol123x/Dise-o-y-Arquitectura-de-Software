using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaitaDiscoteca.Models;

namespace TaitaDiscoteca.ViewModels;

/// <summary>Campos del formulario "Registrar Nueva Venta".</summary>
public class VentaForm
{
    [Required(ErrorMessage = "Escribe qué productos se vendieron (ej. 2 Cerveza Heineken, 1 Red Bull).")]
    [StringLength(500, ErrorMessage = "El detalle no puede superar los 500 caracteres.")]
    [Display(Name = "Detalle de Productos")]
    public string Detalle { get; set; } = string.Empty;

    /// <summary>Opcional: si se deja vacío se calcula con los precios del inventario.</summary>
    [Range(0.01, 99999999.99, ErrorMessage = "El total debe ser mayor que cero.")]
    [Display(Name = "Total (S/)")]
    public decimal? Total { get; set; }

    [Required(ErrorMessage = "Selecciona el método de pago.")]
    [Display(Name = "Método de Pago")]
    public string MetodoPago { get; set; } = TaitaDiscoteca.Constants.MetodoPago.Efectivo;
}

public class VentasViewModel
{
    public VentaForm Form { get; set; } = new();

    [ValidateNever] public SelectList MetodosPago { get; set; } = default!;
    [ValidateNever] public List<Venta> Historial { get; set; } = new();
}
