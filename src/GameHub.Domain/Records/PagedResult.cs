namespace GameHub.Domain.Records;

public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, bool HasNext)
    where T : class;
