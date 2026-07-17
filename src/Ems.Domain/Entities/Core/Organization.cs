using Ems.Domain.Common;

namespace Ems.Domain.Entities.Core;

/// <summary>
/// Top-level tenant. Row-level multi-tenancy anchors on Company.Id.
/// </summary>
public class Company : BaseEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? LegalName { get; set; }
    public string? TaxCode { get; set; }
    public string? DefaultCurrencyCode { get; set; }
    public string? DefaultLanguageCode { get; set; }
    public string? TimeZoneId { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Factory> Factories { get; set; } = new List<Factory>();
    public ICollection<Department> Departments { get; set; } = new List<Department>();
}

/// <summary>
/// A physical site/plant belonging to a company.
/// </summary>
public class Factory : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public long? LocationId { get; set; }
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
    public Location? Location { get; set; }
}

public class Department : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public long? ParentDepartmentId { get; set; }
    public long? CostCenterId { get; set; }
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
    public Department? ParentDepartment { get; set; }
    public CostCenter? CostCenter { get; set; }
}

public class CostCenter : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
}

/// <summary>
/// Generic hierarchical location (country/region/site/building/floor/room).
/// Reused by factories, warehouses and future modules.
/// </summary>
public class Location : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Type { get; set; }
    public long? ParentLocationId { get; set; }
    public string? CountryCode { get; set; }
    public string? AddressLine { get; set; }
    public bool IsActive { get; set; } = true;

    public Company Company { get; set; } = default!;
    public Location? ParentLocation { get; set; }
}
