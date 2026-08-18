using Codify.Api.Contracts.LessonMaterials;

namespace Codify.Api.Contracts.Lessons;

public record LessonResponse(Guid Id, string Name, int Order, Guid UnitId, string? VideoUrl, IEnumerable<LessonMaterialResponse> Materials);
