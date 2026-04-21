using Ecommerce.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.EntityConfiguration;

internal class DivisionConfiguration : IEntityTypeConfiguration<Division>
{
    public void Configure(EntityTypeBuilder<Division> builder)
    {
        builder.ToTable("Division");
        builder.HasCharSet("utf8");
        builder.UseCollation("utf8_general_ci");

        builder.HasKey(d => d.DivisionId);
    }
}
