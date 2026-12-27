using GameHub.Domain.Entities;
using GameHub.Domain.Records;

namespace GameHub.Application.Interfaces;

public interface IGameService
{
    public Task<Game?> GetGameAsync(int id, CancellationToken ct = default);

    public Task<ICollection<Game>> GetAllGamesAsync(CancellationToken ct = default);

    public Task<ICollection<Game>> GetAllGamesInTransactionAsync(CancellationToken ct = default);

    public Task<PagedResult<Game>> GetGamesPageAsync(
        List<int> platformIds,
        int? genreId,
        string? search,
        int page,
        int pageSize,
        CancellationToken ct = default
    );
}
