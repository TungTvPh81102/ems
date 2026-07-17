using Ems.Application.Common.Models;

namespace Ems.Application.Warehouse.Interfaces;

/// <summary>
/// Posts warehouse documents to the stock ledger. Posting is the single choke point that
/// (1) writes immutable <c>StockMovement</c> rows and (2) updates the materialized
/// <c>StockLevel</c> balances, inside one transaction, so on-hand quantities always
/// reconcile with the ledger.
/// </summary>
public interface IStockPostingService
{
    Task<OperationResult> PostGoodsReceiptAsync(long goodsReceiptId, CancellationToken ct = default);
    Task<OperationResult> PostGoodsIssueAsync(long goodsIssueId, CancellationToken ct = default);
    Task<OperationResult> PostStockTransferAsync(long stockTransferId, CancellationToken ct = default);
    Task<OperationResult> PostStockAdjustmentAsync(long stockAdjustmentId, CancellationToken ct = default);
    Task<OperationResult> PostInventoryCountAsync(long inventoryCountId, CancellationToken ct = default);
}
