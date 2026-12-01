using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaitaDiscoteca.Constants;
using TaitaDiscoteca.Data;
using TaitaDiscoteca.Models;
using TaitaDiscoteca.ViewModels;

namespace TaitaDiscoteca.Controllers;

public class HomeController : Controller
{
    private readonly TaitaDbContext _db;

    public HomeController(TaitaDbContext db) => _db = db;

    public async Task<IActionResult> Index()
    {
        var hoy = DateTime.Today;
        var manana = hoy.AddDays(1);
        var ventasHoy = _db.Ventas.AsNoTracking().Where(v => v.FechaVenta >= hoy && v.FechaVenta < manana);

        var vm = new DashboardViewModel
        {
            VentasHoyTotal = await ventasHoy.SumAsync(v => (decimal?)v.Total) ?? 0m,
            VentasHoyCantidad = await ventasHoy.CountAsync(),
            ProductosActivos = await _db.Productos.CountAsync(p => p.Estado),
            ProductosStockBajo = await _db.Productos.CountAsync(p => p.Estado && p.Stock <= Inventario.StockBajo),
            UltimasVentas = await _db.Ventas
                .Include(v => v.Detalles).ThenInclude(d => d.Producto)
                .AsNoTracking()
                .OrderByDescending(v => v.FechaVenta)
                .Take(5)
                .ToListAsync()
        };
        return View(vm);
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
