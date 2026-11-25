using GameHub.Domain.Entities;
using GameHub.Domain.Repositories;
using GameHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GameHub.Infrastructure.Repositories;

public class GameRepository : IGameRepository
{
    private readonly AppDbContext _db;

    public GameRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Game?> GetGameAsync(int id, CancellationToken ct = default) =>
        await _db.Games.FirstOrDefaultAsync(g => g.Id == id, ct);

    public async Task<ICollection<Game>> GetGamesAsync(CancellationToken ct = default) =>
        await _db.Games.ToListAsync(ct);
}
