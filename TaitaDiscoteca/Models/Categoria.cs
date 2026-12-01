using System.ComponentModel.DataAnnotations;

namespace TaitaDiscoteca.Models;

public class Categoria
{
    [Key]
    public int IdCategoria { get; set; }

    [Required, StringLength(50)]
    public string Nombre { get; set; } = string.Empty;

    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}
