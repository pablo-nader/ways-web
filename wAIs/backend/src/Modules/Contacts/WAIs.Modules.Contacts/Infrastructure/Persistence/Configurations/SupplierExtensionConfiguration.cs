using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Contacts.Domain;

namespace WAIs.Modules.Contacts.Infrastructure.Persistence.Configurations;

internal sealed class SupplierExtensionConfiguration : IEntityTypeConfiguration<SupplierExtension>
{
    public void Configure(EntityTypeBuilder<SupplierExtension> builder)
    {
        builder.ToTable("supplier_extensions");
        builder.HasKey(x => x.ContactId);
        builder.Property(x => x.OrderPickupDays).HasConversion<int>();
        builder.Property(x => x.DeliveryDays).HasConversion<int>();
        builder.Property(x => x.MinimumOrderAmount).HasPrecision(18, 2);
        builder.Property(x => x.Notes).HasMaxLength(1000);
    }
}
