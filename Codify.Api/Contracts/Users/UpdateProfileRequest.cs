namespace Codify.Api.Contracts.Users;

public record UpdateProfileRequest(
	string FirstName,
	string LastName,
	string? PhoneNumber
);