namespace Codify.Api.Contracts.Users;

public record UserProfileResponse(
	string Id,
	string FirstName,
	string LastName,
	string? Email,
	string? PhoneNumber,
	string Code
);