using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Catalog.Domain;

namespace WAIs.Modules.Catalog.Infrastructure.Persistence.Configurations;

internal sealed class PriceListItemHistoryConfiguration : IEntityTypeConfiguration<PriceListItemHistory>
{
    public void Configure(EntityTypeBuilder<PriceListItemHistory> builder)
    {
        builder.ToTable("price_list_item_history");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.PriceOld).HasPrecision(18, 4);
        builder.Property(x => x.PriceNew).HasPrecision(18, 4);
        builder.HasIndex(x => new { x.PriceListId, x.ProductId, x.BranchId, x.ChangedAt });
    }
}
