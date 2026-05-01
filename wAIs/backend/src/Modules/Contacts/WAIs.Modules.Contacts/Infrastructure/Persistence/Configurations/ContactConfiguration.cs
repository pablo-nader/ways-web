using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Contacts.Domain;

namespace WAIs.Modules.Contacts.Infrastructure.Persistence.Configurations;

internal sealed class ContactConfiguration : IEntityTypeConfiguration<Contact>
{
    public void Configure(EntityTypeBuilder<Contact> builder)
    {
        builder.ToTable("contacts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).IsRequired().HasMaxLength(64);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(300);
        builder.Property(x => x.FiscalIdentifier).HasMaxLength(20);
        builder.Property(x => x.DocumentNumber).HasMaxLength(20);
        builder.Property(x => x.FiscalCondition).HasConversion<int>();
        builder.Property(x => x.Address).HasMaxLength(300);
        builder.Property(x => x.City).HasMaxLength(120);
        builder.Property(x => x.Province).HasMaxLength(120);
        builder.Property(x => x.PostalCode).HasMaxLength(20);
        builder.Property(x => x.Phone).HasMaxLength(40);
        builder.Property(x => x.MobilePhone).HasMaxLength(40);
        builder.Property(x => x.Email).HasMaxLength(200);
        builder.Property(x => x.Website).HasMaxLength(300);
        builder.Property(x => x.Notes).HasMaxLength(2000);
        builder.HasIndex(x => new { x.ClientId, x.Code }).IsUnique();
        builder.HasIndex(x => new { x.ClientId, x.FiscalIdentifier });
        builder.HasIndex(x => new { x.ClientId, x.IsCustomer });
        builder.HasIndex(x => new { x.ClientId, x.IsSupplier });
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
