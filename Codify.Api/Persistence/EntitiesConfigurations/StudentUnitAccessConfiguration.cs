using Codify.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codify.Api.EntitiesConfigurations;

public class StudentUnitAccessConfiguration : IEntityTypeConfiguration<StudentUnitAccess>
{
	public void Configure(EntityTypeBuilder<StudentUnitAccess> builder)
	{
		builder.HasIndex(a => a.UserId);
		builder.HasIndex(a => a.UnitId);

		// A student can have at most one ACTIVE access row per unit. Revoked
		// (IsActive = false) rows are excluded by the filter, so access
		// history can keep accumulating without ever tripping this index -
		// same filtered-unique-index pattern as AssessmentConfiguration.
		builder.HasIndex(a => new { a.UserId, a.UnitId })
			.IsUnique()
			.HasFilter("[IsActive] = 1");

		// Restrict on all three FKs: access history must never be silently
		// destroyed as a side effect of deleting a user or a unit.
		builder.HasOne(a => a.User)
			.WithMany()
			.HasForeignKey(a => a.UserId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(a => a.Unit)
			.WithMany()
			.HasForeignKey(a => a.UnitId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(a => a.GrantedBy)
			.WithMany()
			.HasForeignKey(a => a.GrantedById)
			.OnDelete(DeleteBehavior.Restrict);
	}
}
