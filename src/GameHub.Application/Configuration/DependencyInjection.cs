using GameHub.Application.Interfaces;
using GameHub.Application.Services;
using Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IPlatformService, PlatformService>();
        return services;
    }
}
