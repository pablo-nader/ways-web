using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Contacts.Domain;

namespace WAIs.Modules.Contacts.Infrastructure.Persistence.Configurations;

internal sealed class ProductSupplierConfiguration : IEntityTypeConfiguration<ProductSupplier>
{
    public void Configure(EntityTypeBuilder<ProductSupplier> builder)
    {
        builder.ToTable("product_suppliers");
        builder.HasKey(x => new { x.ProductId, x.SupplierId });
        builder.Property(x => x.SupplierProductCode).HasMaxLength(64);
        builder.Property(x => x.CostPrice).HasPrecision(18, 4);
        builder.Property(x => x.Notes).HasMaxLength(1000);
        builder.HasIndex(x => x.SupplierId);
        builder.HasIndex(x => new { x.ClientId, x.ProductId });
    }
}
