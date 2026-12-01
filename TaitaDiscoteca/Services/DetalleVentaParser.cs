using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using TaitaDiscoteca.Models;

namespace TaitaDiscoteca.Services;

public record LineaVenta(Producto Producto, int Cantidad);

public class ResultadoDetalle
{
    public List<LineaVenta> Lineas { get; } = new();
    public List<string> Errores { get; } = new();
}

/// <summary>
/// Convierte el texto del campo "Detalle de Productos" (ej. "2 Cervezas Heineken, 1 Red Bull")
/// en líneas de venta, buscando cada producto en el inventario.
/// Acepta "2 Red Bull", "2x Red Bull", "2 x Red Bull" o solo "Red Bull" (= 1 unidad);
/// ignora mayúsculas, tildes y plurales simples (Cervezas = Cerveza).
/// </summary>
public static class DetalleVentaParser
{
    // [cantidad opcional] + nombre del producto
    private static readonly Regex ItemRegex =
        new(@"^\s*(?:(\d{1,4})(?:\s*[xX]\s+|\s+))?(.+?)\s*$", RegexOptions.Compiled);

    public static ResultadoDetalle Parse(string detalle, IReadOnlyList<Producto> catalogo)
    {
        var resultado = new ResultadoDetalle();
        var claves = catalogo.Select(p => (Producto: p, Clave: Normalizar(p.Nombre))).ToList();

        var items = detalle.Split(new[] { ',', ';', '\n', '\r' },
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (items.Length == 0)
        {
            resultado.Errores.Add("Escribe al menos un producto.");
            return resultado;
        }

        foreach (var item in items)
        {
            var m = ItemRegex.Match(item);
            var cantidad = m.Groups[1].Success ? int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) : 1;
            var texto = m.Groups[2].Value;

            if (cantidad <= 0)
            {
                resultado.Errores.Add($"La cantidad de \"{texto}\" debe ser mayor que cero.");
                continue;
            }

            var clave = Normalizar(texto);
            var candidatos = claves.Where(c => c.Clave == clave).ToList();
            if (candidatos.Count == 0)
                candidatos = claves.Where(c => c.Clave.Contains(clave, StringComparison.Ordinal)).ToList();

            if (candidatos.Count == 0)
            {
                resultado.Errores.Add($"No se encontró \"{texto}\" en el inventario.");
                continue;
            }
            if (candidatos.Count > 1)
            {
                resultado.Errores.Add($"\"{texto}\" es ambiguo ({string.Join(", ", candidatos.Select(c => c.Producto.Nombre))}). Escribe el nombre completo.");
                continue;
            }

            var producto = candidatos[0].Producto;
            var i = resultado.Lineas.FindIndex(l => l.Producto.IdProducto == producto.IdProducto);
            if (i >= 0)
                resultado.Lineas[i] = resultado.Lineas[i] with { Cantidad = resultado.Lineas[i].Cantidad + cantidad };
            else
                resultado.Lineas.Add(new LineaVenta(producto, cantidad));
        }

        foreach (var l in resultado.Lineas.Where(l => l.Cantidad > l.Producto.Stock))
            resultado.Errores.Add($"Stock insuficiente de {l.Producto.Nombre}: pides {l.Cantidad} y hay {l.Producto.Stock}.");

        return resultado;
    }

    /// <summary>Minúsculas, sin tildes y con plurales simples reducidos ("Cervezas" → "cerveza").</summary>
    public static string Normalizar(string texto)
    {
        var descompuesto = texto.Trim().ToLowerInvariant().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(descompuesto.Length);
        foreach (var ch in descompuesto)
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                sb.Append(ch);

        var palabras = sb.ToString()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(w => w.Length > 3 && w.EndsWith('s') ? w[..^1] : w);

        return string.Join(' ', palabras);
    }
}
