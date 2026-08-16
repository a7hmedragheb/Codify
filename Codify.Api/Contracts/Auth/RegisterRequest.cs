namespace Codify.Api.Contracts.Auth;

public record RegisterRequest(
	string Email,
	string FirstName,
	string LastName,
	string PhoneNumber,
	string Password,
	string ConfirmPassword
);