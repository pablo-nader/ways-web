using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Catalog.Domain;

namespace WAIs.Modules.Catalog.Infrastructure.Persistence.Configurations;

internal sealed class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("stock_movements");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.MovementType).HasConversion<int>();
        builder.Property(x => x.Quantity).HasPrecision(18, 4);
        builder.Property(x => x.QuantityBefore).HasPrecision(18, 4);
        builder.Property(x => x.QuantityAfter).HasPrecision(18, 4);
        builder.Property(x => x.Notes).HasMaxLength(1000);
        builder.Property(x => x.ReferenceType).HasMaxLength(64);
        builder.HasIndex(x => new { x.ProductId, x.BranchId, x.CreatedAt });
        builder.HasIndex(x => x.BranchId);
    }
}
