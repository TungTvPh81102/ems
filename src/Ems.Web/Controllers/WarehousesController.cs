using Ems.Application.Common.Interfaces;
using Ems.Domain.Entities.Warehouse;
using Ems.Domain.Enums;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ems.Web.Controllers;

public class WarehousesController : AppControllerBase
{
    private readonly IEmsDbContext _db;

    public WarehousesController(IEmsDbContext db, ICurrentUserService currentUser) : base(currentUser) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Factories = await _db.Factories.Where(f => f.CompanyId == CompanyId)
            .Select(f => new { v = f.Id, t = f.Name }).ToListAsync();
        ViewBag.Managers = await _db.Employees.Where(e => e.CompanyId == CompanyId)
            .Select(e => new { v = e.Id, t = e.DisplayName }).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> List()
    {
        var req = DataTablesRequest.From(Request.Form);
        var query = _db.Warehouses.Where(w => w.CompanyId == CompanyId);
        var total = await query.CountAsync();

        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search;
            query = query.Where(w => w.Code.Contains(s) || w.Name.Contains(s));
        }
        var filtered = await query.CountAsync();

        query = (req.OrderColumnName, req.OrderDir) switch
        {
            ("name", "desc") => query.OrderByDescending(w => w.Name),
            ("name", _) => query.OrderBy(w => w.Name),
            (_, "desc") => query.OrderByDescending(w => w.Code),
            _ => query.OrderBy(w => w.Code)
        };

        var data = await query.Skip(req.Start).Take(req.Length)
            .Select(w => new
            {
                id = w.Id,
                code = w.Code,
                name = w.Name,
                type = w.Type.ToString(),
                factory = w.Factory != null ? w.Factory.Name : "",
                isActive = w.IsActive
            }).ToListAsync();

        return Json(Page(req.Draw, data, total, filtered));
    }

    [HttpGet]
    public async Task<IActionResult> Get(long id)
    {
        var w = await _db.Warehouses.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (w is null) return NotFound();
        return Json(new
        {
            id = w.Id, code = w.Code, name = w.Name, type = (int)w.Type,
            factoryId = w.FactoryId, managerEmployeeId = w.ManagerEmployeeId, isActive = w.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] WarehouseRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Code) || string.IsNullOrWhiteSpace(req.Name))
            return Failure("Code and Name are required.");

        var duplicate = await _db.Warehouses.AnyAsync(w =>
            w.CompanyId == CompanyId && w.Code == req.Code && w.Id != (req.Id ?? 0));
        if (duplicate) return Failure($"Warehouse code '{req.Code}' already exists.");

        Warehouse entity;
        if (req.Id is > 0)
        {
            entity = await _db.Warehouses.FirstOrDefaultAsync(w => w.Id == req.Id && w.CompanyId == CompanyId)
                ?? throw new InvalidOperationException("Not found");
        }
        else
        {
            entity = new Warehouse { CompanyId = CompanyId };
            _db.Warehouses.Add(entity);
        }

        entity.Code = req.Code;
        entity.Name = req.Name;
        entity.Type = (WarehouseType)req.Type;
        entity.FactoryId = req.FactoryId;
        entity.ManagerEmployeeId = req.ManagerEmployeeId;
        entity.IsActive = req.IsActive;

        await _db.SaveChangesAsync();
        return Saved(entity.Id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var w = await _db.Warehouses.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (w is null) return NotFound();
        if (await _db.WarehouseZones.AnyAsync(z => z.WarehouseId == id))
            return Failure("Cannot delete a warehouse that has zones.");
        _db.Warehouses.Remove(w);
        await _db.SaveChangesAsync();
        return Saved();
    }
}
