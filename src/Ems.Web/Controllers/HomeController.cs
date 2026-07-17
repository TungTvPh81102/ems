using Ems.Application.Warehouse.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Ems.Web.Controllers;

public class HomeController : Controller
{
    private readonly IDashboardService _dashboard;

    public HomeController(IDashboardService dashboard) => _dashboard = dashboard;

    public async Task<IActionResult> Index()
    {
        ViewBag.Kpis = await _dashboard.GetKpisAsync();
        ViewBag.RecentMovements = await _dashboard.GetRecentMovementsAsync();
        ViewBag.LowStock = await _dashboard.GetLowStockItemsAsync();
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> StockByCategory()
        => Json(await _dashboard.GetStockValueByCategoryAsync());

    [HttpGet]
    public async Task<IActionResult> MovementTrend()
        => Json(await _dashboard.GetMonthlyMovementTrendAsync());

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
