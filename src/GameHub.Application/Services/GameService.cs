using GameHub.Application.Interfaces;
using GameHub.Domain.Entities;
using GameHub.Domain.Records;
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

    public async Task<ICollection<Game>> GetAllGamesAsync(CancellationToken ct = default) =>
        await _repo.GetAllGamesAsync(ct);

    public async Task<ICollection<Game>> GetAllGamesInTransactionAsync(
        CancellationToken ct = default
    ) => await _repo.GetAllGamesInTransactionAsync(ct);

    public async Task<PagedResult<Game>> GetGamesPageAsync(
        List<int> platformIds,
        int? genreId,
        string? search,
        int page,
        int pageSize,
        CancellationToken ct
    )
    {
        return await _repo.GetGamesPageAsync(platformIds, genreId, search, page, pageSize, ct);
    }
}
