using Ems.Application.Common.Interfaces;
using Ems.Domain.Entities.Warehouse;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ems.Web.Controllers;

public class ShelvesController : AppControllerBase
{
    private readonly IEmsDbContext _db;

    public ShelvesController(IEmsDbContext db, ICurrentUserService currentUser) : base(currentUser) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Zones = await _db.WarehouseZones.Where(z => z.CompanyId == CompanyId)
            .Select(z => new { v = z.Id, t = z.Warehouse.Code + " / " + z.Name }).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> List()
    {
        var req = DataTablesRequest.From(Request.Form);
        var query = _db.Shelves.Where(s => s.CompanyId == CompanyId);
        var total = await query.CountAsync();
        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search;
            query = query.Where(x => x.Code.Contains(s) || x.Name.Contains(s));
        }
        var filtered = await query.CountAsync();
        query = req.OrderDir == "desc" ? query.OrderByDescending(s => s.Code) : query.OrderBy(s => s.Code);
        var data = await query.Skip(req.Start).Take(req.Length)
            .Select(s => new { id = s.Id, code = s.Code, name = s.Name, zone = s.WarehouseZone.Name, isActive = s.IsActive })
            .ToListAsync();
        return Json(Page(req.Draw, data, total, filtered));
    }

    [HttpGet]
    public async Task<IActionResult> Get(long id)
    {
        var s = await _db.Shelves.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (s is null) return NotFound();
        return Json(new { id = s.Id, warehouseZoneId = s.WarehouseZoneId, code = s.Code, name = s.Name, isActive = s.IsActive });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] ShelfRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Code) || string.IsNullOrWhiteSpace(req.Name))
            return Failure("Code and Name are required.");
        if (req.WarehouseZoneId <= 0) return Failure("Zone is required.");

        Shelf entity;
        if (req.Id is > 0)
            entity = await _db.Shelves.FirstAsync(s => s.Id == req.Id && s.CompanyId == CompanyId);
        else
        {
            entity = new Shelf { CompanyId = CompanyId };
            _db.Shelves.Add(entity);
        }
        entity.WarehouseZoneId = req.WarehouseZoneId;
        entity.Code = req.Code;
        entity.Name = req.Name;
        entity.IsActive = req.IsActive;
        await _db.SaveChangesAsync();
        return Saved(entity.Id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var s = await _db.Shelves.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (s is null) return NotFound();
        if (await _db.BinLocations.AnyAsync(b => b.ShelfId == id))
            return Failure("Cannot delete a shelf that has bins.");
        _db.Shelves.Remove(s);
        await _db.SaveChangesAsync();
        return Saved();
    }
}
