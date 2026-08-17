namespace Codify.Api.Contracts.Curriculums;

public record CurriculumResponse(Guid Id, string Name, IEnumerable<CurriculumUnitResponse> Units);
