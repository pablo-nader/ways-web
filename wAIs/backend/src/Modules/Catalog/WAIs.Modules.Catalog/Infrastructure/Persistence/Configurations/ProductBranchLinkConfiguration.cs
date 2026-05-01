using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Catalog.Domain;

namespace WAIs.Modules.Catalog.Infrastructure.Persistence.Configurations;

internal sealed class ProductBranchLinkConfiguration : IEntityTypeConfiguration<ProductBranchLink>
{
    public void Configure(EntityTypeBuilder<ProductBranchLink> builder)
    {
        builder.ToTable("product_branch_links");
        builder.HasKey(x => new { x.ProductId, x.BranchId });
        builder.HasIndex(x => x.BranchId);
    }
}
