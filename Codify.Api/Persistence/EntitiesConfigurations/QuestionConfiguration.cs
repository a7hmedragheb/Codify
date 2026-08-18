using Codify.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codify.Api.EntitiesConfigurations;

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
	public void Configure(EntityTypeBuilder<Question> builder)
	{
		builder.HasOne(q => q.Assessment)
			.WithMany(a => a.Questions)
			.HasForeignKey(q => q.AssessmentId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}
