using GameHub.Domain.Entities;

namespace GameHub.Application.Interfaces;

public interface IPlatformService
{
    public Task<Platform?> GetPlatformAsync(int id, CancellationToken ct = default);

    public Task<ICollection<Platform>> GetPlatformsAsync(CancellationToken ct = default);
}
