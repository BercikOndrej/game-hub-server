using GameHub.Domain.Entities;

namespace GameHub.Domain.Repositories;

public interface IGameRepository
{
    public Task<Game?> GetGameAsync(int id, CancellationToken ct = default);
    public Task<ICollection<Game>> GetGamesAsync(CancellationToken ct = default);
}
