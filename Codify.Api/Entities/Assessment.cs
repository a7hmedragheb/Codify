namespace Codify.Api.Entities;

public class Assessment
{
	public Guid Id { get; set; } = Guid.CreateVersion7();

	public string Title { get; set; } = default!;

	public string? Description { get; set; }

	public AssessmentType Type { get; set; }

	public int TimeLimitMinutes { get; set; }

	public int PassingScore { get; set; }

	public int MaxAttempts { get; set; }

	public bool IsPublished { get; set; }

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

	public DateTime? UpdatedAt { get; set; }

	// Only set when Type == LessonQuiz.
	public Guid? LessonId { get; set; }
	public Lesson? Lesson { get; set; }

	// Only set when Type == UnitExam.
	public Guid? UnitId { get; set; }
	public Unit? Unit { get; set; }

	public ICollection<Question> Questions { get; set; } = [];

	// Only populated when Type == ComprehensiveExam.
	public ICollection<AssessmentUnit> AssessmentUnits { get; set; } = [];

	public ICollection<AssessmentAttempt> Attempts { get; set; } = [];
}
