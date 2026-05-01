using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Catalog.Domain;

namespace WAIs.Modules.Catalog.Infrastructure.Persistence.Configurations;

internal sealed class TaxRateConfiguration : IEntityTypeConfiguration<TaxRate>
{
    public void Configure(EntityTypeBuilder<TaxRate> builder)
    {
        builder.ToTable("tax_rates");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(200);
        builder.Property(x => x.Percentage).HasPrecision(8, 4);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
