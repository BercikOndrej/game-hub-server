using GameHub.Domain.Entities;

namespace GameHub.Domain.Repositories;

public interface IGenreRepository
{
    public Task<Genre?> GetGenreAsync(int id, CancellationToken ct);
    public Task<ICollection<Genre>> GetGenresAsync(CancellationToken ct);
}
