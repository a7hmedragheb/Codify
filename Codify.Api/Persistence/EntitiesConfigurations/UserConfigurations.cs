using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codify.Api.Persistence.EntitiesConfigurations;

public class UserConfigurations : IEntityTypeConfiguration<ApplicationUser>
{
	public void Configure(EntityTypeBuilder<ApplicationUser> builder)
	{
		builder.Property(u => u.FirstName)
			.HasMaxLength(250)
			.IsRequired();

		builder.Property(u => u.LastName)
			.HasMaxLength(250)
			.IsRequired();

		builder.HasIndex(x => x.Code)
			.IsUnique();

		builder
			.OwnsMany(u => u.RefreshTokens)
			.ToTable("RefreshTokens")
			.WithOwner()
			.HasForeignKey("UserId");


		//Define Data
		builder.HasData(new ApplicationUser
		{
			Id = DefaultUsers.Admin.Id,
			FirstName = DefaultUsers.Admin.FirstName,
			LastName = DefaultUsers.Admin.LastName,
			PhoneNumber = DefaultUsers.Admin.PhoneNumber,
			UserName = DefaultUsers.Admin.Email,
			NormalizedUserName = DefaultUsers.Admin.Email.ToUpper(),
			Email = DefaultUsers.Admin.Email,
			NormalizedEmail = DefaultUsers.Admin.Email.ToUpper(),
			SecurityStamp = DefaultUsers.Admin.SecurityStamp,
			ConcurrencyStamp = DefaultUsers.Admin.ConcurrencyStamp,
			EmailConfirmed = true,
			PasswordHash = DefaultUsers.Admin.PasswordHash
		});
	}
}