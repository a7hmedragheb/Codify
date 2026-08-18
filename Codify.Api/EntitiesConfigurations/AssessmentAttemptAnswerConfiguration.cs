using Codify.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codify.Api.EntitiesConfigurations;

public class AssessmentAttemptAnswerConfiguration : IEntityTypeConfiguration<AssessmentAttemptAnswer>
{
	public void Configure(EntityTypeBuilder<AssessmentAttemptAnswer> builder)
	{
		builder.HasOne(a => a.Attempt)
			.WithMany(a => a.Answers)
			.HasForeignKey(a => a.AttemptId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasOne(a => a.Question)
			.WithMany()
			.HasForeignKey(a => a.QuestionId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(a => a.SelectedAnswer)
			.WithMany()
			.HasForeignKey(a => a.SelectedAnswerId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}
