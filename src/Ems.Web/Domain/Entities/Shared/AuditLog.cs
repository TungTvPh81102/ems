using Ems.Domain.Common;

namespace Ems.Domain.Entities.Shared;

/// <summary>
/// Append-only audit trail of data changes (who/what/when/before/after). High-volume table:
/// designed for future range partitioning on CreatedDate and archival. Not soft-deleted.
/// </summary>
public class AuditLog : IEntity
{
    public long Id { get; set; }
    public long? CompanyId { get; set; }
    public string EntityType { get; set; } = default!;
    public string EntityId { get; set; } = default!;
    public string Action { get; set; } = default!; // Insert / Update / Delete
    public string? ChangedBy { get; set; }
    public DateTime ChangedDate { get; set; } = DateTime.UtcNow;
    /// <summary>JSON snapshot of changed columns { column: { old, new } }.</summary>
    public string? ChangesJson { get; set; }
}
