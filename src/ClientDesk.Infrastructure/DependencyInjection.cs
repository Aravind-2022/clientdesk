using ClientDesk.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ClientDesk.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(o => o
            .UseNpgsql(connectionString, npgsql => npgsql.EnableRetryOnFailure(3)) // hosted DBs can blip or wake slowly
            .UseSnakeCaseNamingConvention());

        services.AddScoped<IProjectService, EfProjectService>();
        services.AddScoped<IClientService, EfClientService>();
        return services;
    }
}