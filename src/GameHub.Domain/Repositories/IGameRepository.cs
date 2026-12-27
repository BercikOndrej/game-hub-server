using GameHub.Domain.Entities;
using GameHub.Domain.Records;

namespace GameHub.Domain.Repositories;

public interface IGameRepository
{
    public Task<Game?> GetGameAsync(int id, CancellationToken ct);

    public Task<ICollection<Game>> GetAllGamesAsync(CancellationToken ct);
    public Task<ICollection<Game>> GetAllGamesInTransactionAsync(CancellationToken ct);

    public Task<PagedResult<Game>> GetGamesPageAsync(
        List<int> platformIds,
        int? genreId,
        string? search,
        int page,
        int pageSize,
        CancellationToken ct
    );
}
