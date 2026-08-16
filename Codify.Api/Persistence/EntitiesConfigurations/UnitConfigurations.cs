namespace Codify.Api.Persistence.EntitiesConfigurations;

public class UnitConfigurations : IEntityTypeConfiguration<Unit>
{
	public void Configure(EntityTypeBuilder<Unit> builder)
	{
		builder.Property(x => x.Name)
			.IsRequired()
			.HasMaxLength(200);

		builder.Property(x => x.Order)
			.IsRequired();

		builder.HasOne(x => x.Curriculum)
			.WithMany(x => x.Units)
			.HasForeignKey(x => x.CurriculumId)
			.OnDelete(DeleteBehavior.Restrict);
	}
}