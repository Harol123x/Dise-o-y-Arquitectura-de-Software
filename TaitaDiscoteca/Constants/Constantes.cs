namespace TaitaDiscoteca.Constants;

public static class RolIds
{
    public const int Administrador = 1;
    public const int Vendedor = 2;
}

public static class RolNombres
{
    public const string Administrador = "Administrador";
    public const string Vendedor = "Vendedor";
}

public static class MetodoPago
{
    public const string Efectivo = "Efectivo";
    public const string Yape = "Yape";
    public const string Plin = "Plin";
    public const string Tarjeta = "Tarjeta";

    public static readonly string[] Todos = { Efectivo, Yape, Plin, Tarjeta };
}

public static class Inventario
{
    /// <summary>Con este stock (o menos) el producto se marca como "Stock bajo".</summary>
    public const int StockBajo = 10;
}
