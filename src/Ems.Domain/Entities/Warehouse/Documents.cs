using Ems.Domain.Common;
using Ems.Domain.Entities.Core;
using Ems.Domain.Enums;

namespace Ems.Domain.Entities.Warehouse;

/// <summary>Inbound document: receiving stock into a warehouse.</summary>
public class GoodsReceipt : TenantEntity
{
    public string DocumentNumber { get; set; } = default!;
    public long WarehouseId { get; set; }
    public DateTime DocumentDate { get; set; } = DateTime.UtcNow;
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public string? SupplierReference { get; set; }
    public long? ReceivedByEmployeeId { get; set; }
    public DateTime? PostedDate { get; set; }
    public string? Notes { get; set; }

    public Company Company { get; set; } = default!;
    public Warehouse Warehouse { get; set; } = default!;
    public ICollection<GoodsReceiptLine> Lines { get; set; } = new List<GoodsReceiptLine>();
}

public class GoodsReceiptLine : TenantEntity
{
    public long GoodsReceiptId { get; set; }
    public long StockItemId { get; set; }
    public long BinLocationId { get; set; }
    public long? BatchId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }

    public Company Company { get; set; } = default!;
    public GoodsReceipt GoodsReceipt { get; set; } = default!;
    public StockItem StockItem { get; set; } = default!;
    public BinLocation BinLocation { get; set; } = default!;
    public Batch? Batch { get; set; }
}

/// <summary>Outbound document: issuing stock out of a warehouse.</summary>
public class GoodsIssue : TenantEntity
{
    public string DocumentNumber { get; set; } = default!;
    public long WarehouseId { get; set; }
    public DateTime DocumentDate { get; set; } = DateTime.UtcNow;
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public long? RequestedByEmployeeId { get; set; }
    public long? DepartmentId { get; set; }
    public long? CostCenterId { get; set; }
    public DateTime? PostedDate { get; set; }
    public string? Notes { get; set; }

    public Company Company { get; set; } = default!;
    public Warehouse Warehouse { get; set; } = default!;
    public ICollection<GoodsIssueLine> Lines { get; set; } = new List<GoodsIssueLine>();
}

public class GoodsIssueLine : TenantEntity
{
    public long GoodsIssueId { get; set; }
    public long StockItemId { get; set; }
    public long BinLocationId { get; set; }
    public long? BatchId { get; set; }
    public long? SerialNumberId { get; set; }
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }

    public Company Company { get; set; } = default!;
    public GoodsIssue GoodsIssue { get; set; } = default!;
    public StockItem StockItem { get; set; } = default!;
    public BinLocation BinLocation { get; set; } = default!;
    public Batch? Batch { get; set; }
    public SerialNumber? SerialNumber { get; set; }
}

/// <summary>Move stock between two bins (optionally across warehouses).</summary>
public class StockTransfer : TenantEntity
{
    public string DocumentNumber { get; set; } = default!;
    public long SourceWarehouseId { get; set; }
    public long DestinationWarehouseId { get; set; }
    public DateTime DocumentDate { get; set; } = DateTime.UtcNow;
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public long? RequestedByEmployeeId { get; set; }
    public DateTime? PostedDate { get; set; }
    public string? Notes { get; set; }

    public Company Company { get; set; } = default!;
    public Warehouse SourceWarehouse { get; set; } = default!;
    public Warehouse DestinationWarehouse { get; set; } = default!;
    public ICollection<StockTransferLine> Lines { get; set; } = new List<StockTransferLine>();
}

public class StockTransferLine : TenantEntity
{
    public long StockTransferId { get; set; }
    public long StockItemId { get; set; }
    public long SourceBinLocationId { get; set; }
    public long DestinationBinLocationId { get; set; }
    public long? BatchId { get; set; }
    public long? SerialNumberId { get; set; }
    public decimal Quantity { get; set; }

    public Company Company { get; set; } = default!;
    public StockTransfer StockTransfer { get; set; } = default!;
    public StockItem StockItem { get; set; } = default!;
    public BinLocation SourceBinLocation { get; set; } = default!;
    public BinLocation DestinationBinLocation { get; set; } = default!;
    public Batch? Batch { get; set; }
    public SerialNumber? SerialNumber { get; set; }
}

/// <summary>Manual increase/decrease of stock (damage, correction, found stock).</summary>
public class StockAdjustment : TenantEntity
{
    public string DocumentNumber { get; set; } = default!;
    public long WarehouseId { get; set; }
    public DateTime DocumentDate { get; set; } = DateTime.UtcNow;
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public string? Reason { get; set; }
    public long? AdjustedByEmployeeId { get; set; }
    public DateTime? PostedDate { get; set; }
    public string? Notes { get; set; }

    public Company Company { get; set; } = default!;
    public Warehouse Warehouse { get; set; } = default!;
    public ICollection<StockAdjustmentLine> Lines { get; set; } = new List<StockAdjustmentLine>();
}

public class StockAdjustmentLine : TenantEntity
{
    public long StockAdjustmentId { get; set; }
    public long StockItemId { get; set; }
    public long BinLocationId { get; set; }
    public long? BatchId { get; set; }
    /// <summary>Signed adjustment quantity (positive increases stock, negative decreases).</summary>
    public decimal QuantityDelta { get; set; }
    public decimal UnitCost { get; set; }

    public Company Company { get; set; } = default!;
    public StockAdjustment StockAdjustment { get; set; } = default!;
    public StockItem StockItem { get; set; } = default!;
    public BinLocation BinLocation { get; set; } = default!;
    public Batch? Batch { get; set; }
}

/// <summary>Physical inventory count/stock take document.</summary>
public class InventoryCount : TenantEntity
{
    public string DocumentNumber { get; set; } = default!;
    public long WarehouseId { get; set; }
    public DateTime DocumentDate { get; set; } = DateTime.UtcNow;
    public InventoryCountStatus Status { get; set; } = InventoryCountStatus.Draft;
    public long? CountedByEmployeeId { get; set; }
    public DateTime? PostedDate { get; set; }
    public string? Notes { get; set; }

    public Company Company { get; set; } = default!;
    public Warehouse Warehouse { get; set; } = default!;
    public ICollection<InventoryCountLine> Lines { get; set; } = new List<InventoryCountLine>();
}

public class InventoryCountLine : TenantEntity
{
    public long InventoryCountId { get; set; }
    public long StockItemId { get; set; }
    public long BinLocationId { get; set; }
    public long? BatchId { get; set; }
    public decimal SystemQuantity { get; set; }
    public decimal CountedQuantity { get; set; }
    public decimal VarianceQuantity { get; set; }

    public Company Company { get; set; } = default!;
    public InventoryCount InventoryCount { get; set; } = default!;
    public StockItem StockItem { get; set; } = default!;
    public BinLocation BinLocation { get; set; } = default!;
    public Batch? Batch { get; set; }
}
