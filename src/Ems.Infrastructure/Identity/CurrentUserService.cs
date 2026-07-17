using System.Security.Claims;
using Ems.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Ems.Infrastructure.Identity;

/// <summary>
/// Resolves the current principal from the ASP.NET Core HttpContext claims. This is the only
/// place that reads framework auth primitives; the rest of the app depends on
/// <see cref="ICurrentUserService"/>.
/// </summary>
public class CurrentUserService : ICurrentUserService
{
    public const string CompanyIdClaim = "ems:company_id";
    public const string EmployeeIdClaim = "ems:employee_id";
    public const string PermissionClaim = "ems:permission";

    private readonly IHttpContextAccessor _accessor;

    public CurrentUserService(IHttpContextAccessor accessor) => _accessor = accessor;

    private ClaimsPrincipal? User => _accessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public string? UserName => User?.Identity?.Name;

    public long? EmployeeId =>
        long.TryParse(User?.FindFirstValue(EmployeeIdClaim), out var id) ? id : null;

    // Defaults to the seeded demo tenant when unauthenticated (e.g. background/design time).
    public long CompanyId =>
        long.TryParse(User?.FindFirstValue(CompanyIdClaim), out var id) ? id : 1L;

    public IReadOnlyCollection<string> Permissions =>
        User?.FindAll(PermissionClaim).Select(c => c.Value).ToArray() ?? Array.Empty<string>();

    public bool HasPermission(string permissionCode) => Permissions.Contains(permissionCode);
}
