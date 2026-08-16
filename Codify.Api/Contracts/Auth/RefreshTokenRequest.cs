namespace Codify.Api.Contracts.Auth;


public record RefreshTokenRequest(
	string Token,
	string RefreshToken
);