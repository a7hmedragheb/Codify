namespace Codify.Api.Entities;

public class VerificationCode
{
	public Guid Id { get; set; } = Guid.CreateVersion7();
	public string UserId { get; set; } = default!;
	public ApplicationUser User { get; set; } = default!;
	public string CodeHash { get; set; } = default!;
	public VerificationCodeType Type { get; set; }
	public string? IdentityToken { get; set; }
	public DateTime ExpiresAt { get; set; }
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	public DateTime? UsedAt { get; set; }
	public bool IsUsed => UsedAt.HasValue;
	public int Attempts { get; set; } = 0;
}