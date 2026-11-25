using GameHub.Application.Interfaces;
using GameHub.Domain.Entities;
using GameHub.Domain.Repositories;

namespace GameHub.Application.Services;

public class PlatformService : IPlatformService
{
    private readonly IPlatformRepository _repository;

    public PlatformService(IPlatformRepository repository)
    {
        _repository = repository;
    }

    public async Task<Platform?> GetPlatformAsync(int id, CancellationToken ct = default) =>
        await _repository.GetPlatformAsync(id, ct);

    public async Task<ICollection<Platform>> GetPlatformsAsync(CancellationToken ct = default) =>
        await _repository.GetPlatformsAsync(ct);
}
