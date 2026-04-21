using Ecommerce.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.EntityConfiguration;

internal class OfferRedemptionConfiguration : IEntityTypeConfiguration<OfferRedemption>
{
    public void Configure(EntityTypeBuilder<OfferRedemption> builder)
    {
        builder.ToTable("OfferRedemption");
        builder.HasCharSet("utf8");
        builder.UseCollation("utf8_general_ci");

        builder.HasKey(r => r.OfferRedemptionId);

        builder.HasOne(r => r.Offer)
            .WithMany(o => o.OfferRedemptions)
            .HasForeignKey(r => r.OfferId);

        builder.HasOne(r => r.OrderItem)
            .WithOne(oi => oi.OfferRedemption)
            .HasForeignKey<OfferRedemption>(r => r.OrderItemId);

        builder.HasOne(r => r.User)
            .WithMany(u => u.OfferRedemptions)
            .HasForeignKey(r => r.UserId)
            .IsRequired(false);

        builder.HasOne(r => r.Product)
            .WithMany(p => p.OfferRedemptions)
            .HasForeignKey(r => r.ProductId)
            .IsRequired(false);
    }
}
