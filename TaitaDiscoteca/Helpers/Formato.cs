using System.Globalization;

namespace TaitaDiscoteca.Helpers;

/// <summary>Formatos de presentación usados en las vistas (ej. "S/ 120.00", "Hoy, 10:35 PM").</summary>
public static class Formato
{
    public static string Soles(decimal valor) =>
        "S/ " + valor.ToString("N2", CultureInfo.InvariantCulture);

    public static string FechaHora(DateTime fecha)
    {
        var hora = fecha.ToString("hh:mm tt", CultureInfo.InvariantCulture);
        if (fecha.Date == DateTime.Today) return $"Hoy, {hora}";
        if (fecha.Date == DateTime.Today.AddDays(-1)) return $"Ayer, {hora}";
        return fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) + ", " + hora;
    }

    public static string Iniciales(string nombre)
    {
        var partes = nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return partes.Length switch
        {
            0 => "?",
            1 => partes[0][..1].ToUpperInvariant(),
            _ => (partes[0][..1] + partes[1][..1]).ToUpperInvariant()
        };
    }

    public static string PrimerNombre(string nombre) =>
        nombre.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? nombre;
}
