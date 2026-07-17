using Ems.Application.Common.Interfaces;
using Ems.Domain.Entities.Warehouse;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ems.Web.Controllers;

public class CategoriesController : AppControllerBase
{
    private readonly IEmsDbContext _db;

    public CategoriesController(IEmsDbContext db, ICurrentUserService currentUser) : base(currentUser) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Parents = await _db.StockItemCategories.Where(c => c.CompanyId == CompanyId)
            .Select(c => new { v = c.Id, t = c.Name }).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> List()
    {
        var req = DataTablesRequest.From(Request.Form);
        var query = _db.StockItemCategories.Where(c => c.CompanyId == CompanyId);
        var total = await query.CountAsync();
        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search;
            query = query.Where(c => c.Code.Contains(s) || c.Name.Contains(s));
        }
        var filtered = await query.CountAsync();
        query = req.OrderDir == "desc" ? query.OrderByDescending(c => c.Code) : query.OrderBy(c => c.Code);
        var data = await query.Skip(req.Start).Take(req.Length)
            .Select(c => new { id = c.Id, code = c.Code, name = c.Name, parent = c.ParentCategory != null ? c.ParentCategory.Name : "", isActive = c.IsActive })
            .ToListAsync();
        return Json(Page(req.Draw, data, total, filtered));
    }

    [HttpGet]
    public async Task<IActionResult> Tree()
    {
        var itemCounts = await _db.StockItems.Where(i => i.CompanyId == CompanyId)
            .GroupBy(i => i.CategoryId).Select(g => new { g.Key, Count = g.Count() }).ToListAsync();
        var counts = itemCounts.ToDictionary(x => x.Key, x => x.Count);
        var nodes = await _db.StockItemCategories.Where(c => c.CompanyId == CompanyId)
            .Select(c => new { c.Id, c.Code, c.Name, c.ParentCategoryId, c.IsActive })
            .ToListAsync();
        var data = nodes.Select(c => new
        {
            id = c.Id,
            code = c.Code,
            name = c.Name,
            parentId = c.ParentCategoryId,
            isActive = c.IsActive,
            itemCount = counts.TryGetValue(c.Id, out var n) ? n : 0
        });
        return Json(data);
    }

    [HttpGet]
    public async Task<IActionResult> Get(long id)
    {
        var c = await _db.StockItemCategories.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (c is null) return NotFound();
        return Json(new { id = c.Id, code = c.Code, name = c.Name, parentCategoryId = c.ParentCategoryId, isActive = c.IsActive });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] CategoryRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Code) || string.IsNullOrWhiteSpace(req.Name))
            return Failure("Code and Name are required.");
        if (await _db.StockItemCategories.AnyAsync(c => c.CompanyId == CompanyId && c.Code == req.Code && c.Id != (req.Id ?? 0)))
            return Failure($"Category code '{req.Code}' already exists.");

        StockItemCategory entity;
        if (req.Id is > 0)
            entity = await _db.StockItemCategories.FirstAsync(c => c.Id == req.Id && c.CompanyId == CompanyId);
        else
        {
            entity = new StockItemCategory { CompanyId = CompanyId };
            _db.StockItemCategories.Add(entity);
        }
        entity.Code = req.Code;
        entity.Name = req.Name;
        entity.ParentCategoryId = req.ParentCategoryId == entity.Id ? null : req.ParentCategoryId;
        entity.IsActive = req.IsActive;
        await _db.SaveChangesAsync();
        return Saved(entity.Id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var c = await _db.StockItemCategories.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (c is null) return NotFound();
        if (await _db.StockItems.AnyAsync(i => i.CategoryId == id))
            return Failure("Cannot delete a category with stock items.");
        _db.StockItemCategories.Remove(c);
        await _db.SaveChangesAsync();
        return Saved();
    }
}
