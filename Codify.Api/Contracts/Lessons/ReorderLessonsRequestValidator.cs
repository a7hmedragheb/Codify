namespace Codify.Api.Contracts.Lessons;

public class ReorderLessonsRequestValidator : AbstractValidator<ReorderLessonsRequest>
{
	public ReorderLessonsRequestValidator()
	{
		RuleFor(x => x.OrderedLessonIds)
			.NotEmpty();
	}
}
