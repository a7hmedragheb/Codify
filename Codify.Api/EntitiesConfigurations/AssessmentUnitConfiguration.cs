using Codify.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codify.Api.EntitiesConfigurations;

public class AssessmentUnitConfiguration : IEntityTypeConfiguration<AssessmentUnit>
{
	public void Configure(EntityTypeBuilder<AssessmentUnit> builder)
	{
		// Composite key also guarantees a Unit cannot be added twice to the
		// same ComprehensiveExam.
		builder.HasKey(au => new { au.AssessmentId, au.UnitId });

		builder.HasOne(au => au.Assessment)
			.WithMany(a => a.AssessmentUnits)
			.HasForeignKey(au => au.AssessmentId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasOne(au => au.Unit)
			.WithMany()
			.HasForeignKey(au => au.UnitId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}
