namespace Ems.Domain.Common;

/// <summary>
/// Marker for entities that expose a strongly-typed identity key.
/// </summary>
public interface IEntity
{
    long Id { get; }
}

/// <summary>
/// Audit columns applied to every business table (see DB conventions).
/// </summary>
public interface IAuditableEntity
{
    DateTime CreatedDate { get; set; }
    string? CreatedBy { get; set; }
    DateTime? ModifiedDate { get; set; }
    string? ModifiedBy { get; set; }
}

/// <summary>
/// Soft-delete columns applied to every business table.
/// </summary>
public interface ISoftDeleteEntity
{
    bool IsDeleted { get; set; }
    DateTime? DeletedDate { get; set; }
    string? DeletedBy { get; set; }
}

/// <summary>
/// Entities scoped to a tenant (row-level multi-tenancy via CompanyId).
/// </summary>
public interface ITenantEntity
{
    long CompanyId { get; set; }
}

/// <summary>
/// Base class carrying the mandatory Id, audit, soft-delete and concurrency columns.
/// bigint IDENTITY primary key by convention.
/// </summary>
public abstract class BaseEntity : IEntity, IAuditableEntity, ISoftDeleteEntity
{
    public long Id { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDate { get; set; }
    public string? ModifiedBy { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedDate { get; set; }
    public string? DeletedBy { get; set; }

    // Optimistic concurrency token (SQL Server rowversion).
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}

/// <summary>
/// Base class for tenant-scoped business entities.
/// </summary>
public abstract class TenantEntity : BaseEntity, ITenantEntity
{
    public long CompanyId { get; set; }
}
