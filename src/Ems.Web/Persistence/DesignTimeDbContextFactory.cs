using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Ems.Persistence;

/// <summary>
/// Enables `dotnet ef` at design time without booting the whole web host. The connection
/// string is read from the EMS_MIGRATIONS_CONNECTION env var; if that is not set it is
/// composed from local defaults plus the SA password in the MSSQL_SA_PASSWORD env var, so
/// no credential is ever committed to source control.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<EmsDbContext>
{
    public EmsDbContext CreateDbContext(string[] args)
    {
        var saPassword = Environment.GetEnvironmentVariable("MSSQL_SA_PASSWORD") ?? "";
        var connectionString = Environment.GetEnvironmentVariable("EMS_MIGRATIONS_CONNECTION")
            ?? $"Server=localhost,1433;Database=EmsDb;User Id=sa;Password={saPassword};TrustServerCertificate=True;Encrypt=False";

        var options = new DbContextOptionsBuilder<EmsDbContext>()
            .UseSqlServer(connectionString, sql => sql.MigrationsAssembly(typeof(EmsDbContext).Assembly.FullName))
            .Options;

        return new EmsDbContext(options);
    }
}
