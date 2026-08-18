using Codify.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codify.Api.EntitiesConfigurations;

public class QuestionAnswerConfiguration : IEntityTypeConfiguration<QuestionAnswer>
{
	public void Configure(EntityTypeBuilder<QuestionAnswer> builder)
	{
		builder.HasOne(qa => qa.Question)
			.WithMany(q => q.Answers)
			.HasForeignKey(qa => qa.QuestionId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}
