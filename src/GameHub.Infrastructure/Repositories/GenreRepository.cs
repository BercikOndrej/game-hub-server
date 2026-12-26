using GameHub.Domain.Entities;
using GameHub.Domain.Repositories;
using GameHub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GameHub.Infrastructure.Repositories;

public class GenreRepository : IGenreRepository
{
    private readonly AppDbContext _db;

    public GenreRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Genre?> GetGenreAsync(int id, CancellationToken ct) =>
        await _db.Genres.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id, ct);

    public async Task<ICollection<Genre>> GetGenresAsync(CancellationToken ct) =>
        await _db.Genres.AsNoTracking().OrderBy(g => g.Name).ToListAsync(ct);
}
