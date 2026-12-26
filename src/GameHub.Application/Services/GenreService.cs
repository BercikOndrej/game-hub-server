using GameHub.Application.Interfaces;
using GameHub.Domain.Entities;
using GameHub.Domain.Repositories;

namespace GameHub.Application.Services;

public class GenreService : IGenreService
{
    private readonly IGenreRepository _repo;

    public GenreService(IGenreRepository repo)
    {
        _repo = repo;
    }

    public async Task<Genre?> GetGenreAsync(int id, CancellationToken ct) =>
        await _repo.GetGenreAsync(id, ct);

    public async Task<ICollection<Genre>> GetGenresAsync(CancellationToken ct) =>
        await _repo.GetGenresAsync(ct);
}
