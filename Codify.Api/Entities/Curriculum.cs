namespace Codify.Api.Entities;
public class Curriculum
{
	public Guid Id { get; set; } = Guid.CreateVersion7();

	public string Name { get; set; } = default!;

	public ICollection<Unit> Units { get; set; } = [];
}