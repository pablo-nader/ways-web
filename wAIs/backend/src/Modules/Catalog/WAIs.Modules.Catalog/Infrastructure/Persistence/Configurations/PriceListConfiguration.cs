using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Catalog.Domain;

namespace WAIs.Modules.Catalog.Infrastructure.Persistence.Configurations;

internal sealed class PriceListConfiguration : IEntityTypeConfiguration<PriceList>
{
    public void Configure(EntityTypeBuilder<PriceList> builder)
    {
        builder.ToTable("price_lists");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.DefaultMarginPercent).HasPrecision(10, 4);
        builder.Property(x => x.RoundingAmount).HasPrecision(18, 4);
        builder.HasIndex(x => new { x.ClientId, x.Code }).IsUnique();
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
