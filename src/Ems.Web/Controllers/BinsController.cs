using Ems.Application.Common.Interfaces;
using Ems.Domain.Entities.Warehouse;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ems.Web.Controllers;

public class BinsController : AppControllerBase
{
    private readonly IEmsDbContext _db;

    public BinsController(IEmsDbContext db, ICurrentUserService currentUser) : base(currentUser) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Shelves = await _db.Shelves.Where(s => s.CompanyId == CompanyId)
            .Select(s => new { v = s.Id, t = s.WarehouseZone.Warehouse.Code + " / " + s.WarehouseZone.Code + " / " + s.Name }).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> List()
    {
        var req = DataTablesRequest.From(Request.Form);
        var query = _db.BinLocations.Where(b => b.CompanyId == CompanyId);
        var total = await query.CountAsync();
        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search;
            query = query.Where(b => b.Code.Contains(s) || b.Name.Contains(s) || (b.Barcode != null && b.Barcode.Contains(s)));
        }
        var filtered = await query.CountAsync();
        query = req.OrderDir == "desc" ? query.OrderByDescending(b => b.Code) : query.OrderBy(b => b.Code);
        var data = await query.Skip(req.Start).Take(req.Length)
            .Select(b => new { id = b.Id, code = b.Code, name = b.Name, barcode = b.Barcode, shelf = b.Shelf.Name, isActive = b.IsActive })
            .ToListAsync();
        return Json(Page(req.Draw, data, total, filtered));
    }

    [HttpGet]
    public async Task<IActionResult> Get(long id)
    {
        var b = await _db.BinLocations.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (b is null) return NotFound();
        return Json(new { id = b.Id, shelfId = b.ShelfId, code = b.Code, name = b.Name, barcode = b.Barcode, isActive = b.IsActive });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] BinRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Code) || string.IsNullOrWhiteSpace(req.Name))
            return Failure("Code and Name are required.");
        if (req.ShelfId <= 0) return Failure("Shelf is required.");

        BinLocation entity;
        if (req.Id is > 0)
            entity = await _db.BinLocations.FirstAsync(b => b.Id == req.Id && b.CompanyId == CompanyId);
        else
        {
            entity = new BinLocation { CompanyId = CompanyId };
            _db.BinLocations.Add(entity);
        }
        entity.ShelfId = req.ShelfId;
        entity.Code = req.Code;
        entity.Name = req.Name;
        entity.Barcode = req.Barcode;
        entity.IsActive = req.IsActive;
        await _db.SaveChangesAsync();
        return Saved(entity.Id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var b = await _db.BinLocations.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (b is null) return NotFound();
        if (await _db.StockLevels.AnyAsync(s => s.BinLocationId == id && s.Quantity != 0))
            return Failure("Cannot delete a bin that holds stock.");
        _db.BinLocations.Remove(b);
        await _db.SaveChangesAsync();
        return Saved();
    }
}
