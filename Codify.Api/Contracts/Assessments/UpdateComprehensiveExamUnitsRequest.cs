namespace Codify.Api.Contracts.Assessments;

public record UpdateComprehensiveExamUnitsRequest(IReadOnlyList<Guid> UnitIds);
