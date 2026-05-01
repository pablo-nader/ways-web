using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Catalog.Domain;

namespace WAIs.Modules.Catalog.Infrastructure.Persistence.Configurations;

internal sealed class ProductCompanyLinkConfiguration : IEntityTypeConfiguration<ProductCompanyLink>
{
    public void Configure(EntityTypeBuilder<ProductCompanyLink> builder)
    {
        builder.ToTable("product_company_links");
        builder.HasKey(x => new { x.ProductId, x.CompanyId });
        builder.HasIndex(x => x.CompanyId);
    }
}
