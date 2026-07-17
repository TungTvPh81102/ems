using Ems.Application.Common.Interfaces;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ems.Web.Controllers;

public class MovementsController : AppControllerBase
{
    private readonly IEmsDbContext _db;

    public MovementsController(IEmsDbContext db, ICurrentUserService currentUser) : base(currentUser) => _db = db;

    public IActionResult Index() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> List()
    {
        var req = DataTablesRequest.From(Request.Form);
        var query = _db.StockMovements.Where(m => m.CompanyId == CompanyId);
        var total = await query.CountAsync();
        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search;
            query = query.Where(m => m.StockItem.Sku.Contains(s) || m.StockItem.Name.Contains(s) || (m.Reference != null && m.Reference.Contains(s)));
        }
        var filtered = await query.CountAsync();
        query = query.OrderByDescending(m => m.MovementDate);
        var data = await query.Skip(req.Start).Take(req.Length)
            .Select(m => new
            {
                movementDate = m.MovementDate,
                sku = m.StockItem.Sku,
                item = m.StockItem.Name,
                bin = m.BinLocation.Code,
                direction = m.Direction.ToString(),
                quantity = m.Quantity,
                unitCost = m.UnitCost,
                sourceType = m.SourceType.ToString(),
                reference = m.Reference
            }).ToListAsync();
        return Json(Page(req.Draw, data, total, filtered));
    }
}
