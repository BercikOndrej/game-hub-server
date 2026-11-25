using GameHub.Domain.Entities;
using GameHub.Domain.Repositories;
using GameHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GameHub.Infrastructure.Repositories;

public class PlatformRepository : IPlatformRepository
{
    private readonly AppDbContext _db;

    public PlatformRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Platform?> GetPlatformAsync(int id, CancellationToken ct = default) =>
        await _db.Platforms.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<ICollection<Platform>> GetPlatformsAsync(CancellationToken ct = default) =>
        await _db.Platforms.ToListAsync(ct);
}
