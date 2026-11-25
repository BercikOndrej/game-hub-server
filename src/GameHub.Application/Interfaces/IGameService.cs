using GameHub.Domain.Entities;

namespace GameHub.Application.Interfaces;

public interface IGameService
{
    public Task<Game?> GetGameAsync(int id, CancellationToken ct = default);

    public Task<ICollection<Game>> GetGamesAsync(CancellationToken ct = default);
}
