using Ems.Application.Common.Interfaces;
using Ems.Domain.Entities.Warehouse;
using Ems.Domain.Enums;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ems.Web.Controllers;

public class StockItemsController : AppControllerBase
{
    private readonly IEmsDbContext _db;

    public StockItemsController(IEmsDbContext db, ICurrentUserService currentUser) : base(currentUser) => _db = db;

    public async Task<IActionResult> Index()
    {
        ViewBag.Categories = await _db.StockItemCategories.Where(c => c.CompanyId == CompanyId)
            .Select(c => new { v = c.Id, t = c.Name }).ToListAsync();
        ViewBag.Units = await _db.UnitsOfMeasure.Where(u => u.CompanyId == CompanyId)
            .Select(u => new { v = u.Id, t = u.Code + " - " + u.Name }).ToListAsync();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> List()
    {
        var req = DataTablesRequest.From(Request.Form);
        var query = _db.StockItems.Where(i => i.CompanyId == CompanyId);
        var total = await query.CountAsync();
        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search;
            query = query.Where(i => i.Sku.Contains(s) || i.Name.Contains(s));
        }
        var filtered = await query.CountAsync();
        query = (req.OrderColumnName, req.OrderDir) switch
        {
            ("name", "desc") => query.OrderByDescending(i => i.Name),
            ("name", _) => query.OrderBy(i => i.Name),
            (_, "desc") => query.OrderByDescending(i => i.Sku),
            _ => query.OrderBy(i => i.Sku)
        };
        var data = await query.Skip(req.Start).Take(req.Length)
            .Select(i => new
            {
                id = i.Id, sku = i.Sku, name = i.Name,
                category = i.Category.Name, unit = i.UnitOfMeasure.Code,
                itemType = i.ItemType.ToString(),
                standardCost = i.StandardCost, isActive = i.IsActive
            }).ToListAsync();
        return Json(Page(req.Draw, data, total, filtered));
    }

    [HttpGet]
    public async Task<IActionResult> Get(long id)
    {
        var i = await _db.StockItems.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (i is null) return NotFound();
        return Json(new
        {
            id = i.Id, sku = i.Sku, name = i.Name, description = i.Description, barcode = i.Barcode,
            itemType = (int)i.ItemType, trackingMode = (int)i.TrackingMode,
            categoryId = i.CategoryId, unitOfMeasureId = i.UnitOfMeasureId,
            reorderLevel = i.ReorderLevel, reorderQuantity = i.ReorderQuantity,
            standardCost = i.StandardCost, isAssetConvertible = i.IsAssetConvertible, isActive = i.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save([FromBody] StockItemRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Sku) || string.IsNullOrWhiteSpace(req.Name))
            return Failure("SKU and Name are required.");
        if (req.CategoryId <= 0 || req.UnitOfMeasureId <= 0)
            return Failure("Category and Unit are required.");
        if (await _db.StockItems.AnyAsync(i => i.CompanyId == CompanyId && i.Sku == req.Sku && i.Id != (req.Id ?? 0)))
            return Failure($"SKU '{req.Sku}' already exists.");

        StockItem entity;
        if (req.Id is > 0)
            entity = await _db.StockItems.FirstAsync(i => i.Id == req.Id && i.CompanyId == CompanyId);
        else
        {
            entity = new StockItem { CompanyId = CompanyId };
            _db.StockItems.Add(entity);
        }
        entity.Sku = req.Sku;
        entity.Name = req.Name;
        entity.Description = req.Description;
        entity.Barcode = req.Barcode;
        entity.ItemType = (StockItemType)req.ItemType;
        entity.TrackingMode = (TrackingMode)req.TrackingMode;
        entity.CategoryId = req.CategoryId;
        entity.UnitOfMeasureId = req.UnitOfMeasureId;
        entity.ReorderLevel = req.ReorderLevel;
        entity.ReorderQuantity = req.ReorderQuantity;
        entity.StandardCost = req.StandardCost;
        entity.IsAssetConvertible = req.IsAssetConvertible;
        entity.IsActive = req.IsActive;
        await _db.SaveChangesAsync();
        return Saved(entity.Id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var i = await _db.StockItems.FirstOrDefaultAsync(x => x.Id == id && x.CompanyId == CompanyId);
        if (i is null) return NotFound();
        if (await _db.StockLevels.AnyAsync(s => s.StockItemId == id && s.Quantity != 0))
            return Failure("Cannot delete an item that still has stock on hand.");
        _db.StockItems.Remove(i);
        await _db.SaveChangesAsync();
        return Saved();
    }
}
