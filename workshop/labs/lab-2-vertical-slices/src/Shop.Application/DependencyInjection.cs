using Microsoft.Extensions.DependencyInjection;
using Shop.Application.Interfaces;
using Shop.Application.Services;

namespace Shop.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IOrderHistoryService, OrderHistoryService>();
        services.AddScoped<ISupportOrderService, SupportOrderService>();
        services.AddScoped<IStatementService, StatementService>();

        return services;
    }
}
