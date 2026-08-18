namespace Codify.Api.Entities;

// Join entity for ComprehensiveExam <-> Unit (many-to-many).
// Composite key (AssessmentId, UnitId) is configured in AssessmentUnitConfiguration.
public class AssessmentUnit
{
	public Guid AssessmentId { get; set; }

	public Assessment Assessment { get; set; } = default!;

	public Guid UnitId { get; set; }

	public Unit Unit { get; set; } = default!;
}
