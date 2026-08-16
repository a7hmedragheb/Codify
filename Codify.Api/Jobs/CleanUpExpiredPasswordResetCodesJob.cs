namespace Codify.Api.Jobs;
public class CleanUpExpiredPasswordResetCodesJob(
	ApplicationDbContext context,
	ILogger<CleanUpExpiredPasswordResetCodesJob> logger)
{
	[AutomaticRetry(Attempts = 3)]
	public async Task ExecuteAsync()
	{
		logger.LogInformation("Starting cleanup of expired codes...");

		var deleted = await context.VerificationCodes
			.Where(x => x.ExpiresAt < DateTime.UtcNow || x.UsedAt != null)
			.ExecuteDeleteAsync();

		logger.LogInformation("Removed {Count} expired codes", deleted);
	}
}