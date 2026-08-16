namespace Codify.Api.Persistence.EntitiesConfigurations;

public class LessonMaterialConfigurations : IEntityTypeConfiguration<LessonMaterial>
{
	public void Configure(EntityTypeBuilder<LessonMaterial> builder)
	{
		builder.Property(x => x.FileName)
			.IsRequired()
			.HasMaxLength(250);

		builder.Property(x => x.FileUrl)
			.IsRequired()
			.HasMaxLength(1000);

		builder.Property(x => x.PublicId)
			.IsRequired()
			.HasMaxLength(500);

		builder.Property(x => x.ContentType)
			.IsRequired()
			.HasMaxLength(100);

		builder.Property(x => x.CreatedAt)
			.IsRequired();

		builder.HasOne(x => x.Lesson)
			.WithMany(x => x.Materials)
			.HasForeignKey(x => x.LessonId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}