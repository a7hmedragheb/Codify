namespace Codify.Api.Entities;

public class QuestionAnswer
{
	public Guid Id { get; set; } = Guid.CreateVersion7();

	public Guid QuestionId { get; set; }

	public Question Question { get; set; } = default!;

	public string Text { get; set; } = default!;

	public bool IsCorrect { get; set; }

	public int Order { get; set; }
}
