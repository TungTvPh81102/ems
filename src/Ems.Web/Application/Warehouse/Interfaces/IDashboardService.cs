namespace Ems.Application.Warehouse.Interfaces;

public record DashboardKpis(
    int WarehouseCount,
    int StockItemCount,
    int LowStockCount,
    int PendingDocumentCount,
    decimal TotalStockValue);

public record CategoryStockValue(string CategoryName, decimal Value, decimal Quantity);

public record RecentMovement(
    DateTime MovementDate,
    string ItemName,
    string Direction,
    decimal Quantity,
    string Reference);

public record LowStockItem(string Sku, string Name, decimal OnHand, decimal ReorderLevel);

public record MonthlyMovement(string Month, decimal InboundQty, decimal OutboundQty);

public interface IDashboardService
{
    Task<DashboardKpis> GetKpisAsync(CancellationToken ct = default);
    Task<IReadOnlyList<CategoryStockValue>> GetStockValueByCategoryAsync(CancellationToken ct = default);
    Task<IReadOnlyList<RecentMovement>> GetRecentMovementsAsync(int take = 10, CancellationToken ct = default);
    Task<IReadOnlyList<LowStockItem>> GetLowStockItemsAsync(int take = 10, CancellationToken ct = default);
    Task<IReadOnlyList<MonthlyMovement>> GetMonthlyMovementTrendAsync(int months = 6, CancellationToken ct = default);
}
