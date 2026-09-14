namespace Codify.Api.Contracts.Students;

// Bound via [FromQuery]. Search matches FirstName/LastName/Email
// substrings, plus an exact Code match when Search is fully numeric.
public record StudentsQueryRequest(string? Search, int Page = 1, int PageSize = 20);
