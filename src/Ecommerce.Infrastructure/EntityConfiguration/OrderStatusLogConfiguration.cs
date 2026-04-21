using Ecommerce.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.EntityConfiguration;

internal class OrderStatusLogConfiguration : IEntityTypeConfiguration<OrderStatusLog>
{
    public void Configure(EntityTypeBuilder<OrderStatusLog> builder)
    {
        builder.ToTable("OrderStatusLog");
        builder.HasCharSet("utf8");
        builder.UseCollation("utf8_general_ci");

        builder.HasKey(l => l.StatusId);

        builder.HasOne(l => l.Order)
            .WithMany(o => o.OrderStatusLogs)
            .HasForeignKey(l => l.OrderId);

        builder.HasOne(l => l.User)
            .WithMany()
            .HasForeignKey(l => l.CreatedBy);
    }
}
