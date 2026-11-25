using GameHub.Application.Interfaces;
using GameHub.Domain.Entities;
using GameHub.Domain.Repositories;

namespace GameHub.Application.Services;

public class GameService : IGameService
{
    private readonly IGameRepository _repo;

    public GameService(IGameRepository repo)
    {
        _repo = repo;
    }

    public async Task<Game?> GetGameAsync(int id, CancellationToken ct = default) =>
        await _repo.GetGameAsync(id, ct);

    public async Task<ICollection<Game>> GetGamesAsync(CancellationToken ct = default) =>
        await _repo.GetGamesAsync(ct);
}
