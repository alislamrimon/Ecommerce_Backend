using Ecommerce.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.EntityConfiguration;

internal class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Cart");
        builder.HasCharSet("utf8");
        builder.UseCollation("utf8_general_ci");

        builder.HasKey(c => c.CartId);

        builder.HasOne(c => c.User)
            .WithOne(u => u.Cart)
            .HasForeignKey<Cart>(c => c.UserId)
            .IsRequired(false);

        builder.HasOne(c => c.Address)
            .WithOne(a => a.Cart)
            .HasForeignKey<Cart>(c => c.AddressId)
            .IsRequired(false);
    }
}
