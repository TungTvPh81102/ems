using Ems.Domain.Common;
using Ems.Domain.Enums;

namespace Ems.Domain.Entities.Core;

/// <summary>
/// Business identity of a person. Has ZERO dependency on the auth mechanism:
/// the link to a credential/principal is held by <see cref="UserAccount"/>, so the
/// auth backend (AD / Azure AD / LDAP / JWT) can be swapped without touching Employee
/// or any table referencing it.
/// </summary>
public class Employee : TenantEntity
{
    public string EmployeeCode { get; set; } = default!;
    public string Username { get; set; } = default!;
    public string DisplayName { get; set; } = default!;
    public string? Email { get; set; }
    public string? Title { get; set; }
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;

    public long? DepartmentId { get; set; }
    public long? FactoryId { get; set; }
    public long? ManagerId { get; set; }

    public Company Company { get; set; } = default!;
    public Department? Department { get; set; }
    public Factory? Factory { get; set; }
    public Employee? Manager { get; set; }
}

/// <summary>
/// Auth seam: maps an external principal (AD SID / Azure AD OID / subject claim) to an
/// <see cref="Employee"/>. Swapping the auth backend only changes Provider/ExternalId,
/// never the Employee table.
/// </summary>
public class UserAccount : TenantEntity
{
    public long EmployeeId { get; set; }
    /// <summary>Auth provider key, e.g. "Local", "ActiveDirectory", "AzureAd".</summary>
    public string Provider { get; set; } = default!;
    /// <summary>Stable external identifier from the provider (SID / OID / sub).</summary>
    public string ExternalId { get; set; } = default!;
    /// <summary>Only populated for the Local provider stub; null for external providers.</summary>
    public string? PasswordHash { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginDate { get; set; }

    public Employee Employee { get; set; } = default!;
}
