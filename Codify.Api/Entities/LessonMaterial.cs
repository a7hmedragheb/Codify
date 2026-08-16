namespace Codify.Api.Entities;

public class LessonMaterial
{
	public Guid Id { get; set; } = Guid.CreateVersion7();

	public Guid LessonId { get; set; }

	public Lesson Lesson { get; set; } = default!;

	public string FileName { get; set; } = default!;

	public string FileUrl { get; set; } = default!;

	public string PublicId { get; set; } = default!;

	public string ContentType { get; set; } = default!;

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}