using Ems.Application.Common.Interfaces;
using Ems.Domain.Entities.Warehouse;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ems.Web.Controllers;

public class ZonesController : AppControllerBase
{
    private readonly IEmsDbContext _db;

    public ZonesController(IEmsDbContext db, ICurrentUserService currentUser) : base(currentUser) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Warehouses = await _db.Warehouses.Where(w => w.CompanyId == CompanyId)
            .Select(w => new { v = w.Id, t = w.Code + " - " + w.Name }).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> List()
    {
        var req = DataTablesRequest.From(Request.Form);
        var query = _db.WarehouseZones.Where(z => z.CompanyId == CompanyId);
        var total = await query.CountAsync();
        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search;
            query = query.Where(z => z.Code.Contains(s) || z.Name.Contains(s));
        }
        var filtered = await query.CountAsync();
        query = req.OrderDir == "desc" ? query.OrderByDescending(z => z.Code) : query.OrderBy(z => z.Code);
        var data = await query.Skip(req.Start).Take(req.Length)
            .Select(z => new { id = z.Id, code = z.Code, name = z.Name, warehouse = z.Warehouse.Name, isActive = z.IsActive })
            .ToListAsync();
        return Json(Page(req.Draw, data, total, filtered));
    }

    [HttpGet]
    public async Task<IActionResult> Get(long id)
    {
        var z = await _db.WarehouseZones.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (z is null) return NotFound();
        return Json(new { id = z.Id, warehouseId = z.WarehouseId, code = z.Code, name = z.Name, isActive = z.IsActive });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] ZoneRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Code) || string.IsNullOrWhiteSpace(req.Name))
            return Failure("Code and Name are required.");
        if (req.WarehouseId <= 0) return Failure("Warehouse is required.");

        WarehouseZone entity;
        if (req.Id is > 0)
            entity = await _db.WarehouseZones.FirstAsync(z => z.Id == req.Id && z.CompanyId == CompanyId);
        else
        {
            entity = new WarehouseZone { CompanyId = CompanyId };
            _db.WarehouseZones.Add(entity);
        }
        entity.WarehouseId = req.WarehouseId;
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
        var z = await _db.WarehouseZones.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (z is null) return NotFound();
        if (await _db.Shelves.AnyAsync(s => s.WarehouseZoneId == id))
            return Failure("Cannot delete a zone that has shelves.");
        _db.WarehouseZones.Remove(z);
        await _db.SaveChangesAsync();
        return Saved();
    }
}
