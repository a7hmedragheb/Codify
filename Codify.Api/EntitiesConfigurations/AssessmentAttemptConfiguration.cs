using Codify.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codify.Api.EntitiesConfigurations;

public class AssessmentAttemptConfiguration : IEntityTypeConfiguration<AssessmentAttempt>
{
	public void Configure(EntityTypeBuilder<AssessmentAttempt> builder)
	{
		builder.Property(a => a.Percentage).HasPrecision(5, 2);

		builder.HasOne(a => a.Assessment)
			.WithMany(a => a.Attempts)
			.HasForeignKey(a => a.AssessmentId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(a => a.User)
			.WithMany()
			.HasForeignKey(a => a.UserId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasIndex(a => new { a.AssessmentId, a.UserId });
	}
}
