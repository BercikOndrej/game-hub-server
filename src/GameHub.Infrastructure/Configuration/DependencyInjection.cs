using GameHub.Domain.Repositories;
using GameHub.Infrastructure.Data;
using GameHub.Infrastructure.DataSource;
using GameHub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GameHub.Infrastructure.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration config
    )
    {
        var connectionString =
            config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Connection string 'DefaultConnection' is not set"
            );

        var dataSource = DataSourceFactory.Create(connectionString);

        services.AddSingleton(dataSource);
        services.AddDbContext<AppDbContext>(options =>
            options
                .UseNpgsql(
                    dataSource,
                    npsql =>
                    {
                        // Enum mapping for db context -> second place where we to do mapping
                        // npsql.MapEnum();
                    }
                )
                .UseSnakeCaseNamingConvention()
        );

        services.AddScoped<IPlatformRepository, PlatformRepository>();
        services.AddScoped<IGameRepository, GameRepository>();
        services.AddScoped<IGenreRepository, GenreRepository>();
        return services;
    }
}
