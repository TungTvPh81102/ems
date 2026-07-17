namespace Ems.Application.Common.Interfaces;

/// <summary>
/// Ambient information about the authenticated principal, resolved from whichever auth
/// backend is active. Application/persistence code depends only on this abstraction, never
/// on ASP.NET Identity, AD or JWT directly.
/// </summary>
public interface ICurrentUserService
{
    bool IsAuthenticated { get; }
    string? UserName { get; }
    long? EmployeeId { get; }
    long CompanyId { get; }
    IReadOnlyCollection<string> Permissions { get; }
    bool HasPermission(string permissionCode);
}
