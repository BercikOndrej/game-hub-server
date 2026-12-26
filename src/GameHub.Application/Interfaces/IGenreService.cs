using GameHub.Domain.Entities;

namespace GameHub.Application.Interfaces;

public interface IGenreService
{
    public Task<Genre?> GetGenreAsync(int id, CancellationToken ct);

    public Task<ICollection<Genre>> GetGenresAsync(CancellationToken ct);
}
