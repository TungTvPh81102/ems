using Ems.Application.Common.Interfaces;
using Ems.Application.Warehouse.Interfaces;
using Ems.Domain.Entities.Warehouse;
using Ems.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Ems.Web.Controllers;

public class StockTransfersController : AppControllerBase
{
    private readonly IEmsDbContext _db;
    private readonly IStockPostingService _posting;

    public StockTransfersController(IEmsDbContext db, IStockPostingService posting, ICurrentUserService currentUser)
        : base(currentUser)
    {
        _db = db;
        _posting = posting;
    }

    public IActionResult Index() => View();

    public async Task<IActionResult> Create()
    {
        await PopulateLookupsAsync();
        return View();
    }

    public async Task<IActionResult> Details(long id)
    {
        var doc = await _db.StockTransfers
            .Include(d => d.SourceWarehouse)
            .Include(d => d.DestinationWarehouse)
            .Include(d => d.Lines).ThenInclude(l => l.StockItem)
            .Include(d => d.Lines).ThenInclude(l => l.SourceBinLocation)
            .Include(d => d.Lines).ThenInclude(l => l.DestinationBinLocation)
            .FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == CompanyId);
        if (doc is null) return NotFound();
        return View(doc);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> List()
    {
        var req = DataTablesRequest.From(Request.Form);
        var query = _db.StockTransfers.Where(d => d.CompanyId == CompanyId);
        var total = await query.CountAsync();
        if (!string.IsNullOrWhiteSpace(req.Search))
        {
            var s = req.Search;
            query = query.Where(d => d.DocumentNumber.Contains(s));
        }
        var filtered = await query.CountAsync();
        query = query.OrderByDescending(d => d.DocumentDate);
        var data = await query.Skip(req.Start).Take(req.Length)
            .Select(d => new
            {
                id = d.Id, documentNumber = d.DocumentNumber,
                source = d.SourceWarehouse.Name, destination = d.DestinationWarehouse.Name,
                documentDate = d.DocumentDate, status = d.Status.ToString(), lineCount = d.Lines.Count
            }).ToListAsync();
        return Json(Page(req.Draw, data, total, filtered));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([FromBody] StockTransferRequest req)
    {
        if (req.SourceWarehouseId <= 0 || req.DestinationWarehouseId <= 0)
            return Failure("Source and destination warehouses are required.");
        var lines = req.Lines.Where(l => l.StockItemId > 0 && l.SourceBinLocationId > 0 && l.DestinationBinLocationId > 0 && l.Quantity > 0).ToList();
        if (lines.Count == 0) return Failure("At least one valid line is required.");

        var doc = new StockTransfer
        {
            CompanyId = CompanyId,
            SourceWarehouseId = req.SourceWarehouseId,
            DestinationWarehouseId = req.DestinationWarehouseId,
            DocumentNumber = await NextNumberAsync(),
            Notes = req.Notes,
            RequestedByEmployeeId = CurrentUser.EmployeeId
        };
        foreach (var l in lines)
        {
            doc.Lines.Add(new StockTransferLine
            {
                CompanyId = CompanyId,
                StockItemId = l.StockItemId,
                SourceBinLocationId = l.SourceBinLocationId,
                DestinationBinLocationId = l.DestinationBinLocationId,
                BatchId = l.BatchId,
                Quantity = l.Quantity
            });
        }
        _db.StockTransfers.Add(doc);
        await _db.SaveChangesAsync();
        return Saved(doc.Id);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post(long id)
    {
        var doc = await _db.StockTransfers.FirstOrDefaultAsync(d => d.Id == id && d.CompanyId == CompanyId);
        if (doc is null) return NotFound();
        var result = await _posting.PostStockTransferAsync(id);
        return result.Succeeded ? Saved(id) : Failure(result.Error ?? "Posting failed.");
    }

    private async Task<string> NextNumberAsync()
    {
        var count = await _db.StockTransfers.IgnoreQueryFilters().CountAsync(d => d.CompanyId == CompanyId);
        return $"TR-{DateTime.UtcNow:yyyy}-{count + 1:D5}";
    }

    private async Task PopulateLookupsAsync()
    {
        ViewBag.Warehouses = await _db.Warehouses.Where(w => w.CompanyId == CompanyId && w.IsActive)
            .Select(w => new { v = w.Id, t = w.Code + " - " + w.Name }).ToListAsync();
        ViewBag.Items = await _db.StockItems.Where(i => i.CompanyId == CompanyId && i.IsActive)
            .Select(i => new { v = i.Id, t = i.Sku + " - " + i.Name }).ToListAsync();
        ViewBag.Bins = await _db.BinLocations.Where(b => b.CompanyId == CompanyId && b.IsActive)
            .Select(b => new { v = b.Id, t = b.Shelf.WarehouseZone.Warehouse.Code + " / " + b.Code }).ToListAsync();
    }
}
