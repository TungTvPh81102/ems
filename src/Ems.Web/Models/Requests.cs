namespace Ems.Web.Models;

public class WarehouseRequest
{
    public long? Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Type { get; set; }
    public long? FactoryId { get; set; }
    public long? ManagerEmployeeId { get; set; }
    public bool IsActive { get; set; }
}

public class CategoryRequest
{
    public long? Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public long? ParentCategoryId { get; set; }
    public bool IsActive { get; set; }
}

public class UnitRequest
{
    public long? Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class StockItemRequest
{
    public long? Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Barcode { get; set; }
    public int ItemType { get; set; }
    public int TrackingMode { get; set; }
    public long CategoryId { get; set; }
    public long UnitOfMeasureId { get; set; }
    public decimal ReorderLevel { get; set; }
    public decimal ReorderQuantity { get; set; }
    public decimal StandardCost { get; set; }
    public bool IsAssetConvertible { get; set; }
    public bool IsActive { get; set; }
}

public class ZoneRequest
{
    public long? Id { get; set; }
    public long WarehouseId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class ShelfRequest
{
    public long? Id { get; set; }
    public long WarehouseZoneId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class BinRequest
{
    public long? Id { get; set; }
    public long ShelfId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Barcode { get; set; }
    public bool IsActive { get; set; }
}

// ---- Document requests ------------------------------------------------

public class DocumentLineRequest
{
    public long StockItemId { get; set; }
    public long BinLocationId { get; set; }
    public long SourceBinLocationId { get; set; }
    public long DestinationBinLocationId { get; set; }
    public long? BatchId { get; set; }
    public decimal Quantity { get; set; }
    public decimal QuantityDelta { get; set; }
    public decimal CountedQuantity { get; set; }
    public decimal UnitCost { get; set; }
}

public class GoodsReceiptRequest
{
    public long WarehouseId { get; set; }
    public string? SupplierReference { get; set; }
    public string? Notes { get; set; }
    public List<DocumentLineRequest> Lines { get; set; } = new();
}

public class GoodsIssueRequest
{
    public long WarehouseId { get; set; }
    public string? Notes { get; set; }
    public List<DocumentLineRequest> Lines { get; set; } = new();
}

public class StockTransferRequest
{
    public long SourceWarehouseId { get; set; }
    public long DestinationWarehouseId { get; set; }
    public string? Notes { get; set; }
    public List<DocumentLineRequest> Lines { get; set; } = new();
}

public class StockAdjustmentRequest
{
    public long WarehouseId { get; set; }
    public string? Reason { get; set; }
    public string? Notes { get; set; }
    public List<DocumentLineRequest> Lines { get; set; } = new();
}

public class InventoryCountRequest
{
    public long WarehouseId { get; set; }
    public string? Notes { get; set; }
    public List<DocumentLineRequest> Lines { get; set; } = new();
}
