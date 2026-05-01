using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Catalog.Domain;

namespace WAIs.Modules.Catalog.Infrastructure.Persistence.Configurations;

internal sealed class PriceListItemConfiguration : IEntityTypeConfiguration<PriceListItem>
{
    public void Configure(EntityTypeBuilder<PriceListItem> builder)
    {
        builder.ToTable("price_list_items");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Price).HasPrecision(18, 4);
        builder.Property(x => x.PriceBeforeRounding).HasPrecision(18, 4);
        builder.HasIndex(x => new { x.PriceListId, x.ProductId, x.BranchId }).IsUnique();
        builder.HasIndex(x => x.ProductId);
    }
}
