namespace Codify.Api.Persistence.EntitiesConfigurations;

public class CurriculumConfigurations : IEntityTypeConfiguration<Curriculum>
{
	public void Configure(EntityTypeBuilder<Curriculum> builder)
	{
		builder.Property(x => x.Name)
			.IsRequired()
			.HasMaxLength(200);
	}
}