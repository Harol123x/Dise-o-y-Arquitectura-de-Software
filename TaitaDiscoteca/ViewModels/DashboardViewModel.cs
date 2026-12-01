using TaitaDiscoteca.Models;

namespace TaitaDiscoteca.ViewModels;

public class DashboardViewModel
{
    public decimal VentasHoyTotal { get; init; }
    public int VentasHoyCantidad { get; init; }
    public int ProductosActivos { get; init; }
    public int ProductosStockBajo { get; init; }
    public List<Venta> UltimasVentas { get; init; } = new();
}
