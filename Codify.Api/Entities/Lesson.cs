namespace Codify.Api.Entities;

public class Lesson
{
	public Guid Id { get; set; } = Guid.CreateVersion7();
	public string Name { get; set; } = default!;
	public int Order { get; set; }
	public Guid UnitId { get; set; }
	public Unit Unit { get; set; } = default!;
	public string? VideoUrl { get; set; }
	public string? VideoPublicId { get; set; }
	public ICollection<LessonMaterial> Materials { get; set; } = [];
}