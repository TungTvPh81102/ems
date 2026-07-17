namespace Ems.Application.Common.Interfaces;

public record AuthenticationResult(bool Succeeded, long? EmployeeId, string? UserName, string? Error);

/// <summary>
/// The swappable authentication seam. Implementations (Local password, Active Directory,
/// Azure AD, LDAP, JWT/IdentityServer) validate credentials and resolve the linked Employee.
/// Registering a different implementation changes the auth backend without touching Employee
/// or any table that references it.
/// </summary>
public interface IAuthenticationProvider
{
    string ProviderKey { get; }
    Task<AuthenticationResult> ValidateCredentialsAsync(string userName, string password, CancellationToken ct = default);
}
