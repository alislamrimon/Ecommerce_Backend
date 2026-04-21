using Ecommerce.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.EntityConfiguration;

internal class CategoryMetaConfiguration : IEntityTypeConfiguration<CategoryMeta>
{
    public void Configure(EntityTypeBuilder<CategoryMeta> builder)
    {
        builder.ToTable("CategoryMeta");
        builder.HasCharSet("utf8");
        builder.UseCollation("utf8_general_ci");

        builder.HasKey(m => m.MetaId);

        builder.HasOne(m => m.Category)
            .WithMany(c => c.Metas)
            .HasForeignKey(m => m.CategoryId);
    }
}
