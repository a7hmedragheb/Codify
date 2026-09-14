namespace Codify.Api.Contracts.Students;

// Maps 1:1 by Mapster convention from ApplicationUser (Id, Code, FirstName,
// LastName, Email, PhoneNumber, IsDisabled all match by name) - no explicit
// Mapster config needed.
public record StudentResponse(
	string Id,
	int Code,
	string FirstName,
	string LastName,
	string? Email,
	string? PhoneNumber,
	bool IsDisabled
);
