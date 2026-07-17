using Ems.Domain.Common;
using Ems.Domain.Entities.Core;
using Ems.Domain.Enums;

namespace Ems.Domain.Entities.Warehouse;

/// <summary>
/// Current on-hand quantity aggregated by (item, bin, batch). Kept as a materialized
/// balance for fast availability queries; the immutable ledger is <see cref="StockMovement"/>.
/// </summary>
public class StockLevel : TenantEntity
{
    public long StockItemId { get; set; }
    public long BinLocationId { get; set; }
    public long? BatchId { get; set; }
    public decimal Quantity { get; set; }
    public decimal ReservedQuantity { get; set; }

    public Company Company { get; set; } = default!;
    public StockItem StockItem { get; set; } = default!;
    public BinLocation BinLocation { get; set; } = default!;
    public Batch? Batch { get; set; }
}

/// <summary>
/// Immutable stock ledger entry. One row per physical quantity change. High-volume table:
/// designed for future range partitioning on CreatedDate and archival (see performance doc).
/// </summary>
public class StockMovement : TenantEntity
{
    public long StockItemId { get; set; }
    public long BinLocationId { get; set; }
    public long? BatchId { get; set; }
    public long? SerialNumberId { get; set; }

    public StockMovementDirection Direction { get; set; }
    /// <summary>Signed quantity: positive for inbound, negative for outbound.</summary>
    public decimal Quantity { get; set; }
    public decimal UnitCost { get; set; }
    public DateTime MovementDate { get; set; } = DateTime.UtcNow;

    public StockMovementSourceType SourceType { get; set; }
    public long SourceDocumentId { get; set; }
    public long? SourceDocumentLineId { get; set; }
    public string? Reference { get; set; }

    public Company Company { get; set; } = default!;
    public StockItem StockItem { get; set; } = default!;
    public BinLocation BinLocation { get; set; } = default!;
    public Batch? Batch { get; set; }
    public SerialNumber? SerialNumber { get; set; }
}
