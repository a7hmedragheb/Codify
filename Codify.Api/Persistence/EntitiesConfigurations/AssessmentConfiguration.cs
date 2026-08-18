using Codify.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codify.Api.EntitiesConfigurations;

public class AssessmentConfiguration : IEntityTypeConfiguration<Assessment>
{
	public void Configure(EntityTypeBuilder<Assessment> builder)
	{
		// One LessonQuiz per Lesson - enforced at the DB level with a
		// filtered unique index so it only applies to rows that actually
		// have a LessonId (UnitExam/ComprehensiveExam rows have LessonId
		// = NULL and are not affected, since SQL Server treats each NULL
		// as distinct in a unique index).
		builder.HasIndex(a => a.LessonId)
			.IsUnique()
			.HasFilter("[LessonId] IS NOT NULL");

		// One UnitExam per Unit - same filtered-unique-index approach.
		// This does NOT prevent a Unit from also appearing in one or more
		// ComprehensiveExams, because that relationship goes through the
		// separate AssessmentUnits join table, not this UnitId column.
		builder.HasIndex(a => a.UnitId)
			.IsUnique()
			.HasFilter("[UnitId] IS NOT NULL");

		builder.HasOne(a => a.Lesson)
			.WithMany()
			.HasForeignKey(a => a.LessonId)
			.OnDelete(DeleteBehavior.Restrict);

		builder.HasOne(a => a.Unit)
			.WithMany()
			.HasForeignKey(a => a.UnitId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}
