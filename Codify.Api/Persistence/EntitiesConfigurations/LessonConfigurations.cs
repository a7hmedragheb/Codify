namespace Codify.Api.Persistence.EntitiesConfigurations;
public class LessonConfigurations : IEntityTypeConfiguration<Lesson>
{
	public void Configure(EntityTypeBuilder<Lesson> builder)
	{
		builder.Property(x => x.Name)
			.IsRequired()
			.HasMaxLength(250);

		builder.Property(x => x.Order)
			.IsRequired();

		builder.HasOne(x => x.Unit)
			.WithMany(x => x.Lessons)
			.HasForeignKey(x => x.UnitId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}