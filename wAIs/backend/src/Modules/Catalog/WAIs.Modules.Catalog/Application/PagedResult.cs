namespace WAIs.Modules.Catalog.Application;

/// <summary>Generic paginated result envelope.</summary>
internal sealed record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);
