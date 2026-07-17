using Ems.Web.Data;
using Ems.Web.Data.Interceptors;
using Ems.Web.Interfaces;
using Ems.Web.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ems.Web;

public static class DependencyInjection
{
    /// <summary>
    /// Registers all application services, infrastructure, and persistence in one call.
    /// Replaces the former AddApplication() + AddInfrastructure() + AddPersistence() chain.
    /// </summary>
    public static IServiceCollection AddEmsServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // ── Application services ──────────────────────────────────────────────
        services.AddScoped<IStockPostingService, StockPostingService>();
        services.AddScoped<IDashboardService, DashboardService>();

        // ── Infrastructure / Identity ────────────────────────────────────────
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddScoped<IAuthenticationProvider, LocalAuthenticationProvider>();

        // ── Persistence / EF Core ────────────────────────────────────────────
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' was not found.");

        services.AddScoped<AuditableEntityInterceptor>();

        services.AddDbContext<EmsDbContext>((sp, options) =>
        {
            options.UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure(
                    maxRetryCount: 5,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd: null);
                sql.MigrationsAssembly(typeof(EmsDbContext).Assembly.FullName);
            });
            options.AddInterceptors(sp.GetRequiredService<AuditableEntityInterceptor>());
        });

        services.AddScoped<IEmsDbContext>(sp => sp.GetRequiredService<EmsDbContext>());

        return services;
    }
}
