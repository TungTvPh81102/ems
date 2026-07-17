using Ems.Domain.Common;
using Ems.Domain.Entities.Core;

namespace Ems.Domain.Entities.Security;

/// <summary>Role for RBAC. Permissions are granted to roles; roles are assigned to employees.</summary>
public class Role : TenantEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public bool IsSystem { get; set; }

    public Company Company { get; set; } = default!;
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}

/// <summary>
/// A discrete, checkable permission (e.g. "Warehouse.GoodsReceipt.Post"). Modeled as
/// DynamicPermission so new modules register permissions without altering existing tables.
/// </summary>
public class DynamicPermission : BaseEntity
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string? ModuleCode { get; set; }
    public string? Category { get; set; }
}

public class RolePermission : TenantEntity
{
    public long RoleId { get; set; }
    public long PermissionId { get; set; }

    public Company Company { get; set; } = default!;
    public Role Role { get; set; } = default!;
    public DynamicPermission Permission { get; set; } = default!;
}

public class EmployeeRole : TenantEntity
{
    public long EmployeeId { get; set; }
    public long RoleId { get; set; }

    public Company Company { get; set; } = default!;
    public Employee Employee { get; set; } = default!;
    public Role Role { get; set; } = default!;
}
