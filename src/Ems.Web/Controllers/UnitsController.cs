using Ems.Application.Common.Interfaces;
using Ems.Domain.Entities.Core;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ems.Web.Controllers;

public class UnitsController : AppControllerBase
{
    private readonly IEmsDbContext _db;

    public UnitsController(IEmsDbContext db, ICurrentUserService currentUser) : base(currentUser) => _db = db;

    public IActionResult Index() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> List()
    {
        var req = DataTablesRequest.From(Request.Form);
        var query = _db.UnitsOfMeasure.Where(u => u.CompanyId == CompanyId);
        var total = await query.CountAsync();
        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search;
            query = query.Where(u => u.Code.Contains(s) || u.Name.Contains(s));
        }
        var filtered = await query.CountAsync();
        query = req.OrderDir == "desc" ? query.OrderByDescending(u => u.Code) : query.OrderBy(u => u.Code);
        var data = await query.Skip(req.Start).Take(req.Length)
            .Select(u => new { id = u.Id, code = u.Code, name = u.Name, isActive = u.IsActive })
            .ToListAsync();
        return Json(Page(req.Draw, data, total, filtered));
    }

    [HttpGet]
    public async Task<IActionResult> Get(long id)
    {
        var u = await _db.UnitsOfMeasure.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (u is null) return NotFound();
        return Json(new { id = u.Id, code = u.Code, name = u.Name, isActive = u.IsActive });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] UnitRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Code) || string.IsNullOrWhiteSpace(req.Name))
            return Failure("Code and Name are required.");
        if (await _db.UnitsOfMeasure.AnyAsync(u => u.CompanyId == CompanyId && u.Code == req.Code && u.Id != (req.Id ?? 0)))
            return Failure($"Unit code '{req.Code}' already exists.");

        UnitOfMeasure entity;
        if (req.Id is > 0)
            entity = await _db.UnitsOfMeasure.FirstAsync(u => u.Id == req.Id && u.CompanyId == CompanyId);
        else
        {
            entity = new UnitOfMeasure { CompanyId = CompanyId };
            _db.UnitsOfMeasure.Add(entity);
        }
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
        var u = await _db.UnitsOfMeasure.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (u is null) return NotFound();
        if (await _db.StockItems.AnyAsync(i => i.UnitOfMeasureId == id))
            return Failure("Cannot delete a unit in use by stock items.");
        _db.UnitsOfMeasure.Remove(u);
        await _db.SaveChangesAsync();
        return Saved();
    }
}
