using Ems.Application.Common.Interfaces;
using Ems.Application.Common.Models;
using Ems.Application.Warehouse.Interfaces;
using Ems.Domain.Entities.Warehouse;
using Ems.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Ems.Application.Warehouse.Services;

/// <inheritdoc />
public class StockPostingService : IStockPostingService
{
    private readonly IEmsDbContext _db;
    private readonly ICurrentUserService _currentUser;

    public StockPostingService(IEmsDbContext db, ICurrentUserService currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<OperationResult> PostGoodsReceiptAsync(long id, CancellationToken ct = default)
    {
        var doc = await _db.GoodsReceipts.Include(d => d.Lines)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
        if (doc is null) return OperationResult.Fail("Document not found.");
        if (doc.Status == DocumentStatus.Posted) return OperationResult.Fail("Document already posted.");
        if (doc.Lines.Count == 0) return OperationResult.Fail("Document has no lines.");

        foreach (var line in doc.Lines)
        {
            AddMovement(new StockMovement
            {
                StockItemId = line.StockItemId,
                BinLocationId = line.BinLocationId,
                BatchId = line.BatchId,
                Direction = StockMovementDirection.In,
                Quantity = line.Quantity,
                UnitCost = line.UnitCost,
                SourceType = StockMovementSourceType.GoodsReceipt,
                SourceDocumentId = doc.Id,
                SourceDocumentLineId = line.Id,
                Reference = doc.DocumentNumber
            });
            await ApplyToStockLevelAsync(line.StockItemId, line.BinLocationId, line.BatchId, line.Quantity, ct);
        }

        doc.Status = DocumentStatus.Posted;
        doc.PostedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return OperationResult.Ok(doc.Id);
    }

    public async Task<OperationResult> PostGoodsIssueAsync(long id, CancellationToken ct = default)
    {
        var doc = await _db.GoodsIssues.Include(d => d.Lines)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
        if (doc is null) return OperationResult.Fail("Document not found.");
        if (doc.Status == DocumentStatus.Posted) return OperationResult.Fail("Document already posted.");
        if (doc.Lines.Count == 0) return OperationResult.Fail("Document has no lines.");

        foreach (var line in doc.Lines)
        {
            var available = await AvailableQtyAsync(line.StockItemId, line.BinLocationId, line.BatchId, ct);
            if (available < line.Quantity)
                return OperationResult.Fail($"Insufficient stock for item {line.StockItemId} in bin {line.BinLocationId}: available {available}, requested {line.Quantity}.");
        }

        foreach (var line in doc.Lines)
        {
            AddMovement(new StockMovement
            {
                StockItemId = line.StockItemId,
                BinLocationId = line.BinLocationId,
                BatchId = line.BatchId,
                SerialNumberId = line.SerialNumberId,
                Direction = StockMovementDirection.Out,
                Quantity = -line.Quantity,
                UnitCost = line.UnitCost,
                SourceType = StockMovementSourceType.GoodsIssue,
                SourceDocumentId = doc.Id,
                SourceDocumentLineId = line.Id,
                Reference = doc.DocumentNumber
            });
            await ApplyToStockLevelAsync(line.StockItemId, line.BinLocationId, line.BatchId, -line.Quantity, ct);
            if (line.SerialNumberId is { } serialId)
                await SetSerialStatusAsync(serialId, SerialStatus.Issued, null, ct);
        }

        doc.Status = DocumentStatus.Posted;
        doc.PostedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return OperationResult.Ok(doc.Id);
    }

    public async Task<OperationResult> PostStockTransferAsync(long id, CancellationToken ct = default)
    {
        var doc = await _db.StockTransfers.Include(d => d.Lines)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
        if (doc is null) return OperationResult.Fail("Document not found.");
        if (doc.Status == DocumentStatus.Posted) return OperationResult.Fail("Document already posted.");
        if (doc.Lines.Count == 0) return OperationResult.Fail("Document has no lines.");

        foreach (var line in doc.Lines)
        {
            var available = await AvailableQtyAsync(line.StockItemId, line.SourceBinLocationId, line.BatchId, ct);
            if (available < line.Quantity)
                return OperationResult.Fail($"Insufficient stock for item {line.StockItemId} in source bin {line.SourceBinLocationId}: available {available}, requested {line.Quantity}.");
        }

        foreach (var line in doc.Lines)
        {
            AddMovement(new StockMovement
            {
                StockItemId = line.StockItemId,
                BinLocationId = line.SourceBinLocationId,
                BatchId = line.BatchId,
                SerialNumberId = line.SerialNumberId,
                Direction = StockMovementDirection.TransferOut,
                Quantity = -line.Quantity,
                SourceType = StockMovementSourceType.StockTransfer,
                SourceDocumentId = doc.Id,
                SourceDocumentLineId = line.Id,
                Reference = doc.DocumentNumber
            });
            AddMovement(new StockMovement
            {
                StockItemId = line.StockItemId,
                BinLocationId = line.DestinationBinLocationId,
                BatchId = line.BatchId,
                SerialNumberId = line.SerialNumberId,
                Direction = StockMovementDirection.TransferIn,
                Quantity = line.Quantity,
                SourceType = StockMovementSourceType.StockTransfer,
                SourceDocumentId = doc.Id,
                SourceDocumentLineId = line.Id,
                Reference = doc.DocumentNumber
            });
            await ApplyToStockLevelAsync(line.StockItemId, line.SourceBinLocationId, line.BatchId, -line.Quantity, ct);
            await ApplyToStockLevelAsync(line.StockItemId, line.DestinationBinLocationId, line.BatchId, line.Quantity, ct);
            if (line.SerialNumberId is { } serialId)
                await SetSerialStatusAsync(serialId, SerialStatus.InStock, line.DestinationBinLocationId, ct);
        }

        doc.Status = DocumentStatus.Posted;
        doc.PostedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return OperationResult.Ok(doc.Id);
    }

    public async Task<OperationResult> PostStockAdjustmentAsync(long id, CancellationToken ct = default)
    {
        var doc = await _db.StockAdjustments.Include(d => d.Lines)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
        if (doc is null) return OperationResult.Fail("Document not found.");
        if (doc.Status == DocumentStatus.Posted) return OperationResult.Fail("Document already posted.");
        if (doc.Lines.Count == 0) return OperationResult.Fail("Document has no lines.");

        foreach (var line in doc.Lines)
        {
            if (line.QuantityDelta < 0)
            {
                var available = await AvailableQtyAsync(line.StockItemId, line.BinLocationId, line.BatchId, ct);
                if (available < -line.QuantityDelta)
                    return OperationResult.Fail($"Adjustment would drive item {line.StockItemId} negative in bin {line.BinLocationId}.");
            }
        }

        foreach (var line in doc.Lines)
        {
            AddMovement(new StockMovement
            {
                StockItemId = line.StockItemId,
                BinLocationId = line.BinLocationId,
                BatchId = line.BatchId,
                Direction = line.QuantityDelta >= 0 ? StockMovementDirection.AdjustmentPlus : StockMovementDirection.AdjustmentMinus,
                Quantity = line.QuantityDelta,
                UnitCost = line.UnitCost,
                SourceType = StockMovementSourceType.StockAdjustment,
                SourceDocumentId = doc.Id,
                SourceDocumentLineId = line.Id,
                Reference = doc.DocumentNumber
            });
            await ApplyToStockLevelAsync(line.StockItemId, line.BinLocationId, line.BatchId, line.QuantityDelta, ct);
        }

        doc.Status = DocumentStatus.Posted;
        doc.PostedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return OperationResult.Ok(doc.Id);
    }

    public async Task<OperationResult> PostInventoryCountAsync(long id, CancellationToken ct = default)
    {
        var doc = await _db.InventoryCounts.Include(d => d.Lines)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
        if (doc is null) return OperationResult.Fail("Document not found.");
        if (doc.Status == InventoryCountStatus.Posted) return OperationResult.Fail("Document already posted.");
        if (doc.Lines.Count == 0) return OperationResult.Fail("Document has no lines.");

        foreach (var line in doc.Lines)
        {
            var system = await AvailableQtyAsync(line.StockItemId, line.BinLocationId, line.BatchId, ct);
            line.SystemQuantity = system;
            line.VarianceQuantity = line.CountedQuantity - system;
            if (line.VarianceQuantity == 0) continue;

            AddMovement(new StockMovement
            {
                StockItemId = line.StockItemId,
                BinLocationId = line.BinLocationId,
                BatchId = line.BatchId,
                Direction = line.VarianceQuantity >= 0 ? StockMovementDirection.AdjustmentPlus : StockMovementDirection.AdjustmentMinus,
                Quantity = line.VarianceQuantity,
                SourceType = StockMovementSourceType.InventoryCount,
                SourceDocumentId = doc.Id,
                SourceDocumentLineId = line.Id,
                Reference = doc.DocumentNumber
            });
            await ApplyToStockLevelAsync(line.StockItemId, line.BinLocationId, line.BatchId, line.VarianceQuantity, ct);
        }

        doc.Status = InventoryCountStatus.Posted;
        doc.PostedDate = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
        return OperationResult.Ok(doc.Id);
    }

    // ---- helpers ---------------------------------------------------------

    private void AddMovement(StockMovement movement)
    {
        movement.CompanyId = _currentUser.CompanyId;
        movement.MovementDate = DateTime.UtcNow;
        _db.StockMovements.Add(movement);
    }

    private async Task<decimal> AvailableQtyAsync(long itemId, long binId, long? batchId, CancellationToken ct)
    {
        var level = await _db.StockLevels.FirstOrDefaultAsync(
            s => s.StockItemId == itemId && s.BinLocationId == binId && s.BatchId == batchId, ct);
        return level is null ? 0m : level.Quantity - level.ReservedQuantity;
    }

    private async Task ApplyToStockLevelAsync(long itemId, long binId, long? batchId, decimal delta, CancellationToken ct)
    {
        var level = await _db.StockLevels.FirstOrDefaultAsync(
            s => s.StockItemId == itemId && s.BinLocationId == binId && s.BatchId == batchId, ct);
        if (level is null)
        {
            level = new StockLevel
            {
                CompanyId = _currentUser.CompanyId,
                StockItemId = itemId,
                BinLocationId = binId,
                BatchId = batchId,
                Quantity = 0m
            };
            _db.StockLevels.Add(level);
        }
        level.Quantity += delta;
    }

    private async Task SetSerialStatusAsync(long serialId, SerialStatus status, long? binId, CancellationToken ct)
    {
        var serial = await _db.SerialNumbers.FirstOrDefaultAsync(s => s.Id == serialId, ct);
        if (serial is null) return;
        serial.Status = status;
        if (binId.HasValue) serial.CurrentBinLocationId = binId;
    }
}
