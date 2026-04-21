using Ecommerce.Domain.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Infrastructure.EntityConfiguration;

internal class AddressBookConfiguration : IEntityTypeConfiguration<AddressBook>
{
    public void Configure(EntityTypeBuilder<AddressBook> builder)
    {
        builder.ToTable("AddressBook");
        builder.HasCharSet("utf8");
        builder.UseCollation("utf8_general_ci");

        builder.HasKey(a => a.AddressId);

        builder.HasOne(a => a.User)
            .WithMany(u => u.AddressBooks)
            .HasForeignKey(a => a.UserId);

        builder.HasOne(a => a.Area)
            .WithMany(ar => ar.AddressBooks)
            .HasForeignKey(a => a.AreaId);
    }
}
