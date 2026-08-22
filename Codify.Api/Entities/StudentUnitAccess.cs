namespace Codify.Api.Entities;

// One row per grant. Revoking sets IsActive = false rather than deleting,
// so access history is preserved - see StudentUnitAccessConfiguration for
// the filtered-unique-index that still prevents duplicate ACTIVE access.
public class StudentUnitAccess
{
	public Guid Id { get; set; } = Guid.CreateVersion7();

	public string UserId { get; set; } = default!;

	public ApplicationUser User { get; set; } = default!;

	public Guid UnitId { get; set; }

	public Unit Unit { get; set; } = default!;

	public DateTime GrantedAt { get; set; } = DateTime.UtcNow;

	public string GrantedById { get; set; } = default!;

	public ApplicationUser GrantedBy { get; set; } = default!;

	public bool IsActive { get; set; } = true;
}
