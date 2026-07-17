using Ems.Application.Common.Interfaces;
using Ems.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Ems.Infrastructure.Identity;

/// <summary>
/// Default authentication provider validating a password stored on <c>UserAccount</c>.
/// Swap this registration for an AD/Azure AD/LDAP/JWT provider to change the auth backend;
/// no Employee-referencing table changes.
/// </summary>
public class LocalAuthenticationProvider : IAuthenticationProvider
{
    public const string Key = "Local";
    public string ProviderKey => Key;

    private readonly IEmsDbContext _db;
    private readonly IPasswordHasher _hasher;

    public LocalAuthenticationProvider(IEmsDbContext db, IPasswordHasher hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    public async Task<AuthenticationResult> ValidateCredentialsAsync(string userName, string password, CancellationToken ct = default)
    {
        var account = await _db.UserAccounts
            .Include(a => a.Employee)
            .FirstOrDefaultAsync(a => a.Provider == Key && a.IsActive && a.Employee.Username == userName, ct);

        if (account is null || string.IsNullOrEmpty(account.PasswordHash))
            return new AuthenticationResult(false, null, null, "Invalid username or password.");

        if (account.Employee.Status != EmployeeStatus.Active)
            return new AuthenticationResult(false, null, null, "Account is not active.");

        if (!_hasher.Verify(password, account.PasswordHash))
            return new AuthenticationResult(false, null, null, "Invalid username or password.");

        account.LastLoginDate = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        return new AuthenticationResult(true, account.EmployeeId, account.Employee.Username, null);
    }
}
