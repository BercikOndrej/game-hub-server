using DotNet.Testcontainers.Builders;
using GameHub.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using Testcontainers.PostgreSql;

namespace GameHub.IntegrationTests;

public class IntegrationTestFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:17-alpine")
        .WithDatabase("testdb")
        .WithUsername("testuser")
        .WithPassword("test")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d =>
                d.ServiceType == typeof(DbContextOptions<AppDbContext>)
            );
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(_dbContainer.GetConnectionString())
            );

            // Raw SQL queries use the data source directly, without this they would hit the real database
            services.RemoveAll<NpgsqlDataSource>();
            services.AddSingleton<NpgsqlDataSource>(_ =>
                NpgsqlDataSource.Create(_dbContainer.GetConnectionString())
            );
        });
    }

    public async Task InitializeAsync()
    {
        await _dbContainer.StartAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.MigrateAsync();
        await SeedData();
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        await _dbContainer.StopAsync();
    }

    private async Task SeedData()
    {
        var dumpFilePath = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "TestData", "seed.sql")
        );

        if (!File.Exists(dumpFilePath))
            throw new FileNotFoundException($"Seed dump not found at {dumpFilePath}");

        var fileName = Path.GetFileName(dumpFilePath);
        var containerDir = "/tmp";
        var containerFilePath = $"{containerDir}/{fileName}";

        await _dbContainer.CopyAsync(dumpFilePath, containerDir);

        var execResult = await _dbContainer.ExecAsync(
            new[]
            {
                "psql",
                "-h",
                "localhost",
                "-U",
                "testuser",
                "-d",
                "testdb",
                "-v",
                "ON_ERROR_STOP=1",
                "-f",
                containerFilePath,
            }
        );

        if (execResult.ExitCode != 0)
        {
            throw new Exception(
                $"Failed to import dump file (exit code {execResult.ExitCode}).\nSTDOUT:\n{execResult.Stdout}\nSTDERR:\n{execResult.Stderr}"
            );
        }
    }
}
