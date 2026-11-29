using GameHub.Domain.Entities;

namespace GameHub.Domain.Repositories;

public interface IPlatformRepository
{
    public Task<Platform?> GetPlatformAsync(int id, CancellationToken ct);
    public Task<ICollection<Platform>> GetPlatformsAsync(CancellationToken ct);
}
