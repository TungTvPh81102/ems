using Ems.Application.Common.Interfaces;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ems.Web.Controllers;

public class StockLevelsController : AppControllerBase
{
    private readonly IEmsDbContext _db;

    public StockLevelsController(IEmsDbContext db, ICurrentUserService currentUser) : base(currentUser) => _db = db;

    public IActionResult Index() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> List()
    {
        var req = DataTablesRequest.From(Request.Form);
        var query = _db.StockLevels.Where(s => s.CompanyId == CompanyId && s.Quantity != 0);
        var total = await query.CountAsync();
        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search;
            query = query.Where(x => x.StockItem.Sku.Contains(s) || x.StockItem.Name.Contains(s) || x.BinLocation.Code.Contains(s));
        }
        var filtered = await query.CountAsync();
        query = query.OrderBy(x => x.StockItem.Sku);
        var data = await query.Skip(req.Start).Take(req.Length)
            .Select(x => new
            {
                sku = x.StockItem.Sku,
                item = x.StockItem.Name,
                bin = x.BinLocation.Shelf.WarehouseZone.Warehouse.Code + " / " + x.BinLocation.Code,
                batch = x.Batch != null ? x.Batch.BatchNumber : "",
                quantity = x.Quantity,
                reserved = x.ReservedQuantity,
                available = x.Quantity - x.ReservedQuantity
            }).ToListAsync();
        return Json(Page(req.Draw, data, total, filtered));
    }
}
