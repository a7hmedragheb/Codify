namespace Codify.Api.Contracts.Auth;

public record AuthResponse(
	string Id,
	string? Email,
	string FirstName,
	string LastName,
	string? PhoneNumber,
	string Token,
	int ExpiresIn
//string RefreshToken,
//DateTime RefreshTokenExpiration
);

public record AuthResult(
	AuthResponse Response,
	string RefreshToken,
	DateTime RefreshTokenExpiration
);