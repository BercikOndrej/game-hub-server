using GameHub.Domain.Entities;
using GameHub.Domain.Records;
using GameHub.Domain.Repositories;
using GameHub.Infrastructure.Data;
using GameHub.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace GameHub.Infrastructure.Repositories;

public class GameRepository : IGameRepository
{
    private readonly AppDbContext _db;
    private readonly NpgsqlDataSource _dataSource;

    public GameRepository(AppDbContext db, NpgsqlDataSource dataSource)
    {
        _db = db;
        _dataSource = dataSource;
    }

    public async Task<Game?> GetGameAsync(int id, CancellationToken ct) =>
        await _db
            .Games.Include(g => g.Platforms)
            .Include(g => g.Genres)
            .FirstOrDefaultAsync(g => g.Id == id, ct);

    public async Task<ICollection<Game>> GetAllGamesAsync(CancellationToken ct) =>
        await _db
            .Games.AsNoTracking()
            .Include(g => g.Platforms)
            .Include(g => g.Genres)
            .ToListAsync(ct);

    public async Task<ICollection<Game>> GetAllGamesInTransactionAsync(CancellationToken ct)
    {
        // Simulation of multiple commands across all db sets
        await using var connection = await _dataSource.OpenConnectionAsync(ct);
        await using var transaction = await connection.BeginTransactionAsync(ct);

        await using var command = new NpgsqlCommand(
            "SELECT id, name, slug, released, background_image, rating FROM games ORDER BY id",
            connection,
            transaction
        );

        var games = new List<Game>();

        // Reader must be disposed before commit - Npgsql can't run COMMIT while a reader is still open
        await using (var reader = await command.ExecuteReaderAsync(ct))
        {
            while (await reader.ReadAsync(ct))
            {
                var game = new Game
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Slug = reader.GetString(2),
                    Released = reader.IsDBNull(3) ? null : reader.GetString(3),
                    BackgroundImage = reader.IsDBNull(4) ? null : reader.GetString(4),
                    Rating = reader.GetFloat(5),
                };
                games.Add(game);
            }
        }

        await transaction.CommitAsync(ct);
        return games;
    }

    public async Task<PagedResult<Game>> GetGamesPageAsync(
        List<int> platformIds,
        int? genreId,
        string? search,
        int page,
        int pageSize,
        CancellationToken ct
    )
    {
        IQueryable<Game> query = _db
            .Games.AsNoTracking()
            .Include(g => g.Platforms)
            .Include(g => g.Genres)
            .Where(g => platformIds.Count == 0 || g.Platforms.Any(p => platformIds.Contains(p.Id)))
            .Where(g => genreId == null || g.Genres.Any(genre => genre.Id == genreId));

        string[] words = (search ?? "").Split(
            ' ',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
        );

        foreach (string word in words)
        {
            string pattern = $"%{word}%";
            query = query.Where(g =>
                EF.Functions.ILike(g.Name, pattern, "\\")
                || EF.Functions.ILike(g.Slug, pattern, "\\")
            );
        }

        return await query
            .OrderByDescending(g => g.Released)
            .ThenBy(g => g.Id)
            .ToPagedResultAsync(page, pageSize, ct);
    }
}
