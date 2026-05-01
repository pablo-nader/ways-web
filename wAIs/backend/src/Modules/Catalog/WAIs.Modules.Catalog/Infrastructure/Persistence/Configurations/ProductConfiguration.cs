using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Catalog.Domain;

namespace WAIs.Modules.Catalog.Infrastructure.Persistence.Configurations;

internal sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(300);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.Property(x => x.ImageUrl).HasMaxLength(500);
        builder.Property(x => x.QuantityPerPresentation).HasPrecision(18, 4);
        builder.Property(x => x.MinimumStock).HasPrecision(18, 4);
        builder.Property(x => x.MinimumOrderQuantity).HasPrecision(18, 4);
        builder.HasIndex(x => new { x.ClientId, x.Code }).IsUnique();
        builder.HasIndex(x => x.BusinessUnitId);
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
