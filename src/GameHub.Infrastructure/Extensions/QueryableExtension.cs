using GameHub.Domain.Records;
using Microsoft.EntityFrameworkCore;

namespace GameHub.Infrastructure.Extensions;

public static class QueryableExtension
{
    public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
        this IQueryable<T> query,
        int page,
        int pageSize,
        CancellationToken ct
    )
        where T : class
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var total = await query.CountAsync(ct);
        var hasNext = total > pageSize * page;
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken: ct);

        return new PagedResult<T>(items, total, hasNext);
    }
}
