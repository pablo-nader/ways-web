using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Contacts.Domain;

namespace WAIs.Modules.Contacts.Infrastructure.Persistence.Configurations;

internal sealed class CustomerExtensionConfiguration : IEntityTypeConfiguration<CustomerExtension>
{
    public void Configure(EntityTypeBuilder<CustomerExtension> builder)
    {
        builder.ToTable("customer_extensions");
        builder.HasKey(x => x.ContactId);
        builder.Property(x => x.CreditLimit).HasPrecision(18, 2);
        builder.Property(x => x.InstagramUrl).HasMaxLength(300);
        builder.Property(x => x.FacebookUrl).HasMaxLength(300);
        builder.Property(x => x.WhatsAppNumber).HasMaxLength(40);
        builder.Property(x => x.TikTokUrl).HasMaxLength(300);
        builder.Property(x => x.OtherSocialMedia).HasMaxLength(1000);
        builder.Property(x => x.InvoicingNotes).HasMaxLength(1000);
    }
}
