using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaitaDiscoteca.Models;

namespace TaitaDiscoteca.ViewModels;

public class ProductosViewModel
{
    public Producto Form { get; set; } = new();

    [ValidateNever] public SelectList Categorias { get; set; } = default!;
    [ValidateNever] public List<Producto> Productos { get; set; } = new();
}
