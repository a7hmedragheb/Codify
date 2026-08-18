namespace Codify.Api.Entities;

public class AssessmentAttempt
{
	public Guid Id { get; set; } = Guid.CreateVersion7();

	public Guid AssessmentId { get; set; }

	public Assessment Assessment { get; set; } = default!;

	public string UserId { get; set; } = default!;

	public ApplicationUser User { get; set; } = default!;

	public int AttemptNumber { get; set; }

	public AttemptStatus Status { get; set; } = AttemptStatus.InProgress;

	public DateTime StartedAt { get; set; } = DateTime.UtcNow;

	public DateTime? SubmittedAt { get; set; }

	public int Score { get; set; }

	public int TotalMarks { get; set; }

	public double Percentage { get; set; }

	public bool IsPassed { get; set; }

	public ICollection<AssessmentAttemptAnswer> Answers { get; set; } = [];
}
