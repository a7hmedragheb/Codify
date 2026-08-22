namespace Codify.Api.Entities;

public class Unit
{
	public Guid Id { get; set; } = Guid.CreateVersion7();

	public string Name { get; set; } = default!;

	public int Order { get; set; }

	// decimal(18,2) - configured in UnitConfiguration. 0 means the unit is free.
	public decimal Price { get; set; }

	public Guid CurriculumId { get; set; }

	public Curriculum Curriculum { get; set; } = default!;

	public ICollection<Lesson> Lessons { get; set; } = [];
}
