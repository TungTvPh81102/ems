using Ems.Application.Common.Interfaces;
using Ems.Application.Warehouse.Interfaces;
using Ems.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Ems.Application.Warehouse.Services;

public class DashboardService : IDashboardService
{
    private readonly IEmsDbContext _db;

    public DashboardService(IEmsDbContext db) => _db = db;

    public async Task<DashboardKpis> GetKpisAsync(CancellationToken ct = default)
    {
        var warehouseCount = await _db.Warehouses.CountAsync(ct);
        var itemCount = await _db.StockItems.CountAsync(ct);

        var onHandByItem = await _db.StockLevels
            .GroupBy(s => s.StockItemId)
            .Select(g => new { StockItemId = g.Key, Qty = g.Sum(x => x.Quantity) })
            .ToListAsync(ct);

        var items = await _db.StockItems
            .Select(i => new { i.Id, i.ReorderLevel, i.StandardCost })
            .ToListAsync(ct);

        var onHandMap = onHandByItem.ToDictionary(x => x.StockItemId, x => x.Qty);
        var lowStock = items.Count(i => onHandMap.GetValueOrDefault(i.Id, 0m) <= i.ReorderLevel && i.ReorderLevel > 0);
        var totalValue = items.Sum(i => onHandMap.GetValueOrDefault(i.Id, 0m) * i.StandardCost);

        var pending = await _db.GoodsReceipts.CountAsync(d => d.Status != DocumentStatus.Posted && d.Status != DocumentStatus.Cancelled, ct)
                    + await _db.GoodsIssues.CountAsync(d => d.Status != DocumentStatus.Posted && d.Status != DocumentStatus.Cancelled, ct)
                    + await _db.StockTransfers.CountAsync(d => d.Status != DocumentStatus.Posted && d.Status != DocumentStatus.Cancelled, ct)
                    + await _db.StockAdjustments.CountAsync(d => d.Status != DocumentStatus.Posted && d.Status != DocumentStatus.Cancelled, ct);

        return new DashboardKpis(warehouseCount, itemCount, lowStock, pending, totalValue);
    }

    public async Task<IReadOnlyList<CategoryStockValue>> GetStockValueByCategoryAsync(CancellationToken ct = default)
    {
        var levels = await _db.StockLevels
            .GroupBy(s => s.StockItemId)
            .Select(g => new { StockItemId = g.Key, Qty = g.Sum(x => x.Quantity) })
            .ToListAsync(ct);
        var qtyMap = levels.ToDictionary(x => x.StockItemId, x => x.Qty);

        var items = await _db.StockItems
            .Select(i => new { i.Id, i.CategoryId, CategoryName = i.Category.Name, i.StandardCost })
            .ToListAsync(ct);

        return items
            .GroupBy(i => i.CategoryName)
            .Select(g => new CategoryStockValue(
                g.Key,
                g.Sum(i => qtyMap.GetValueOrDefault(i.Id, 0m) * i.StandardCost),
                g.Sum(i => qtyMap.GetValueOrDefault(i.Id, 0m))))
            .OrderByDescending(c => c.Value)
            .ToList();
    }

    public async Task<IReadOnlyList<RecentMovement>> GetRecentMovementsAsync(int take = 10, CancellationToken ct = default)
    {
        return await _db.StockMovements
            .OrderByDescending(m => m.MovementDate)
            .Take(take)
            .Select(m => new RecentMovement(
                m.MovementDate,
                m.StockItem.Name,
                m.Direction.ToString(),
                m.Quantity,
                m.Reference ?? string.Empty))
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<LowStockItem>> GetLowStockItemsAsync(int take = 10, CancellationToken ct = default)
    {
        var levels = await _db.StockLevels
            .GroupBy(s => s.StockItemId)
            .Select(g => new { StockItemId = g.Key, Qty = g.Sum(x => x.Quantity) })
            .ToListAsync(ct);
        var qtyMap = levels.ToDictionary(x => x.StockItemId, x => x.Qty);

        var items = await _db.StockItems
            .Where(i => i.ReorderLevel > 0)
            .Select(i => new { i.Sku, i.Name, i.Id, i.ReorderLevel })
            .ToListAsync(ct);

        return items
            .Select(i => new LowStockItem(i.Sku, i.Name, qtyMap.GetValueOrDefault(i.Id, 0m), i.ReorderLevel))
            .Where(x => x.OnHand <= x.ReorderLevel)
            .OrderBy(x => x.OnHand)
            .Take(take)
            .ToList();
    }

    public async Task<IReadOnlyList<MonthlyMovement>> GetMonthlyMovementTrendAsync(int months = 6, CancellationToken ct = default)
    {
        var since = DateTime.UtcNow.AddMonths(-(months - 1));
        since = new DateTime(since.Year, since.Month, 1);

        var raw = await _db.StockMovements
            .Where(m => m.MovementDate >= since)
            .Select(m => new { m.MovementDate.Year, m.MovementDate.Month, m.Quantity })
            .ToListAsync(ct);

        var result = new List<MonthlyMovement>();
        for (var i = 0; i < months; i++)
        {
            var d = since.AddMonths(i);
            var bucket = raw.Where(x => x.Year == d.Year && x.Month == d.Month).ToList();
            result.Add(new MonthlyMovement(
                d.ToString("yyyy-MM"),
                bucket.Where(x => x.Quantity > 0).Sum(x => x.Quantity),
                bucket.Where(x => x.Quantity < 0).Sum(x => -x.Quantity)));
        }
        return result;
    }
}
