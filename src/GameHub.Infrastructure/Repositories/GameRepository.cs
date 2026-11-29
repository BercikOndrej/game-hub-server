using GameHub.Domain.Entities;
using GameHub.Domain.Records;
using GameHub.Domain.Repositories;
using GameHub.Infrastructure.Data;
using GameHub.Infrastructure.Extensions;
using Microsoft.EntityFrameworkCore;

namespace GameHub.Infrastructure.Repositories;

public class GameRepository : IGameRepository
{
    private readonly AppDbContext _db;

    public GameRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Game?> GetGameAsync(int id, CancellationToken ct) =>
        await _db.Games.FirstOrDefaultAsync(g => g.Id == id, ct);

    public async Task<ICollection<Game>> GetAllGamesAsync(CancellationToken ct) =>
        await _db.Games.ToListAsync(ct);

    public async Task<PagedResult<Game>> GetGamesPageAsync(
        int page,
        int pageSize,
        CancellationToken ct
    )
    {
        return await _db
            .Games.AsNoTracking()
            .OrderBy(i => i.Id)
            .ToPagedResultAsync(page, pageSize, ct);
    }
}
