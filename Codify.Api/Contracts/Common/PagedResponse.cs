namespace Codify.Api.Contracts.Common;

public record PagedResponse<T>(IEnumerable<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);
