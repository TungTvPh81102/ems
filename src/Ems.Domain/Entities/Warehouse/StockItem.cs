using Ems.Domain.Common;
using Ems.Domain.Entities.Core;
using Ems.Domain.Enums;

namespace Ems.Domain.Entities.Warehouse;

/// <summary>Hierarchical catalog category for stock items.</summary>
public class StockItemCategory : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public long? ParentCategoryId { get; set; }
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
    public StockItemCategory? ParentCategory { get; set; }
}

/// <summary>Master record for a stockable item (SKU).</summary>
public class StockItem : TenantEntity
{
    public string Sku { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public string? Barcode { get; set; }
    public StockItemType ItemType { get; set; } = StockItemType.Consumable;
    public TrackingMode TrackingMode { get; set; } = TrackingMode.None;

    public long CategoryId { get; set; }
    public long UnitOfMeasureId { get; set; }

    public decimal ReorderLevel { get; set; }
    public decimal ReorderQuantity { get; set; }
    public decimal StandardCost { get; set; }
    public string? CurrencyCode { get; set; }

    /// <summary>Marks an item that can be converted into a managed IT asset (EMS hook).</summary>
    public bool IsAssetConvertible { get; set; }
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
    public StockItemCategory Category { get; set; } = default!;
    public UnitOfMeasure UnitOfMeasure { get; set; } = default!;
}

/// <summary>Batch/lot tracked quantity of an item.</summary>
public class Batch : TenantEntity
{
    public long StockItemId { get; set; }
    public string BatchNumber { get; set; } = default!;
    public DateTime? ManufactureDate { get; set; }
    public DateTime? ExpiryDate { get; set; }
    public string? SupplierReference { get; set; }

    public Company Company { get; set; } = default!;
    public StockItem StockItem { get; set; } = default!;
}

/// <summary>Serial-tracked individual unit of an item.</summary>
public class SerialNumber : TenantEntity
{
    public long StockItemId { get; set; }
    public long? BatchId { get; set; }
    public string Serial { get; set; } = default!;
    public SerialStatus Status { get; set; } = SerialStatus.InStock;
    public long? CurrentBinLocationId { get; set; }

    public Company Company { get; set; } = default!;
    public StockItem StockItem { get; set; } = default!;
    public Batch? Batch { get; set; }
    public BinLocation? CurrentBinLocation { get; set; }
}

/// <summary>
/// EMS hook: records that a serial-tracked stock unit was converted to a managed asset.
/// The asset table lives in the future EMS module; this table captures the seam so the
/// conversion event and its stock movement are auditable in Phase 1.
/// </summary>
public class AssetConversion : TenantEntity
{
    public long SerialNumberId { get; set; }
    public long StockItemId { get; set; }
    public DateTime ConversionDate { get; set; } = DateTime.UtcNow;
    /// <summary>Populated by the EMS module once the asset record exists.</summary>
    public string? AssetReference { get; set; }
    public long? ConvertedByEmployeeId { get; set; }
    public string? Notes { get; set; }

    public Company Company { get; set; } = default!;
    public SerialNumber SerialNumber { get; set; } = default!;
    public StockItem StockItem { get; set; } = default!;
}
