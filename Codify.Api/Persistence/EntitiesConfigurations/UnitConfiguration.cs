using Codify.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Codify.Api.EntitiesConfigurations;

public class UnitConfiguration : IEntityTypeConfiguration<Unit>
{
	public void Configure(EntityTypeBuilder<Unit> builder)
	{
		builder.Property(u => u.Price).HasPrecision(18, 2);
	}
}
