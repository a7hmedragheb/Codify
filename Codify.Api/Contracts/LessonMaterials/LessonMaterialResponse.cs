namespace Codify.Api.Contracts.LessonMaterials;

public record LessonMaterialResponse(Guid Id, Guid LessonId, string FileName, string FileUrl, DateTime CreatedAt);
