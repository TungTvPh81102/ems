using Ems.Application.Warehouse.Interfaces;
using Ems.Application.Warehouse.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Ems.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IStockPostingService, StockPostingService>();
        services.AddScoped<IDashboardService, DashboardService>();
        return services;
    }
}
