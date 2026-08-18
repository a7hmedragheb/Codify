namespace Codify.Api.Entities;

public class AssessmentAttemptAnswer
{
	public Guid Id { get; set; } = Guid.CreateVersion7();

	public Guid AttemptId { get; set; }

	public AssessmentAttempt Attempt { get; set; } = default!;

	public Guid QuestionId { get; set; }

	public Question Question { get; set; } = default!;

	// Null when the student left the question unanswered.
	public Guid? SelectedAnswerId { get; set; }

	public QuestionAnswer? SelectedAnswer { get; set; }

	public bool IsCorrect { get; set; }

	public int AwardedMark { get; set; }
}
