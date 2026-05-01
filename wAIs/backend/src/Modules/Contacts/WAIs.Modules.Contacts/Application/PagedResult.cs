namespace WAIs.Modules.Contacts.Application;

internal sealed record PagedResult<T>(IReadOnlyList<T> Items, int Total, int Page, int PageSize);
