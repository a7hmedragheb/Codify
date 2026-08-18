namespace Codify.Api.Contracts.AssessmentAttempts;

public class SubmitAttemptRequestValidator : AbstractValidator<SubmitAttemptRequest>
{
	public SubmitAttemptRequestValidator()
	{
		RuleFor(x => x.Answers).NotNull();

		RuleForEach(x => x.Answers).ChildRules(answer =>
		{
			answer.RuleFor(a => a.QuestionId).NotEmpty();
		});
	}
}
