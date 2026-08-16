using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codify.Api.Persistence.EntitiesConfigurations;

public class VerificationCodeConfigurations : IEntityTypeConfiguration<VerificationCode>
{
	public void Configure(EntityTypeBuilder<VerificationCode> builder)
	{
		builder.Property(x => x.UserId)
			.IsRequired();

		builder.Property(x => x.CodeHash)
			.IsRequired()
			.HasMaxLength(256);

		builder.Property(x => x.Type)
			.IsRequired();

		builder.Property(x => x.IdentityToken)
			.HasMaxLength(2000);

		builder.Property(x => x.ExpiresAt)
			.IsRequired();

		builder.Property(x => x.CreatedAt)
			.IsRequired();

		builder.Property(x => x.UsedAt);

		builder.Ignore(x => x.IsUsed);

		builder.Property(x => x.Attempts)
			.IsRequired()
			.HasDefaultValue(0);

		//builder.HasQueryFilter(x => !x.User.IsDisabled);
	}
}