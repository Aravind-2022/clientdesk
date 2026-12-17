using ClientDesk.Application;
using Microsoft.Extensions.DependencyInjection;

namespace ClientDesk.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<InMemoryStore>();
        services.AddScoped<IProjectService, InMemoryProjectService>();
        services.AddScoped<IClientService, InMemoryClientService>();
        return services;
    }
}