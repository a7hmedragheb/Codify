using Google.Apis.Auth;

namespace Codify.Api.Services;
public interface IGoogleAuthService
{
	Task<GoogleJsonWebSignature.Payload?> ValidateGoogleTokenAsync(string idToken);
}
