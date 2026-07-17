namespace Ems.Domain.Enums;

public enum EmployeeStatus
{
    Active = 1,
    Inactive = 2,
    Suspended = 3,
    Terminated = 4
}

public enum WarehouseType
{
    General = 1,
    ItStore = 2,
    Spare = 3,
    Quarantine = 4,
    Scrap = 5
}

/// <summary>
/// Direction of a stock movement relative to the warehouse.
/// </summary>
public enum StockMovementDirection
{
    In = 1,
    Out = 2,
    TransferOut = 3,
    TransferIn = 4,
    AdjustmentPlus = 5,
    AdjustmentMinus = 6
}

/// <summary>
/// The document type that originated a stock movement (polymorphic source).
/// </summary>
public enum StockMovementSourceType
{
    GoodsReceipt = 1,
    GoodsIssue = 2,
    StockTransfer = 3,
    StockAdjustment = 4,
    InventoryCount = 5
}

public enum StockItemType
{
    Consumable = 1,
    Equipment = 2,
    SparePart = 3,
    Asset = 4
}

public enum TrackingMode
{
    None = 0,
    Batch = 1,
    Serial = 2,
    BatchAndSerial = 3
}

public enum SerialStatus
{
    InStock = 1,
    Issued = 2,
    InUse = 3,
    UnderRepair = 4,
    Scrapped = 5,
    ConvertedToAsset = 6
}

/// <summary>
/// Shared lifecycle status for warehouse documents (receipt/issue/transfer/adjustment/count).
/// </summary>
public enum DocumentStatus
{
    Draft = 1,
    PendingApproval = 2,
    Approved = 3,
    Posted = 4,
    Rejected = 5,
    Cancelled = 6
}

public enum ApprovalStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Cancelled = 4
}

public enum InventoryCountStatus
{
    Draft = 1,
    InProgress = 2,
    Completed = 3,
    Posted = 4,
    Cancelled = 5
}

public enum DynamicFieldType
{
    Text = 1,
    Number = 2,
    Date = 3,
    DateTime = 4,
    Boolean = 5,
    Dropdown = 6,
    MultiSelect = 7,
    TextArea = 8,
    File = 9,
    Reference = 10
}
