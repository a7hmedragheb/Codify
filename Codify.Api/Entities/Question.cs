namespace Codify.Api.Entities;

public class Question
{
	public Guid Id { get; set; } = Guid.CreateVersion7();

	public Guid AssessmentId { get; set; }

	public Assessment Assessment { get; set; } = default!;

	public string Text { get; set; } = default!;

	public int Mark { get; set; }

	public int Order { get; set; }

	public ICollection<QuestionAnswer> Answers { get; set; } = [];
}
