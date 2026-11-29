using Npgsql;

namespace GameHub.Infrastructure.DataSource;

public static class DataSourceFactory
{
    public static NpgsqlDataSource Create(string connectionString)
    {
        var builder = new NpgsqlDataSourceBuilder(connectionString);

        // Enums mapping
        // builder.MapEnum<GameStatus>();

        return builder.Build();
    }
}
