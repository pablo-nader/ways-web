using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WAIs.Modules.Contacts.Domain;

namespace WAIs.Modules.Contacts.Infrastructure.Persistence.Configurations;

internal sealed class SupplierPaymentAccountConfiguration : IEntityTypeConfiguration<SupplierPaymentAccount>
{
    public void Configure(EntityTypeBuilder<SupplierPaymentAccount> builder)
    {
        builder.ToTable("supplier_payment_accounts");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.AccountType).HasConversion<int>();
        builder.Property(x => x.AccountValue).IsRequired().HasMaxLength(120);
        builder.Property(x => x.BankName).HasMaxLength(200);
        builder.Property(x => x.HolderName).HasMaxLength(200);
        builder.Property(x => x.HolderFiscalId).HasMaxLength(20);
        builder.HasIndex(x => x.ContactId);
        builder.HasQueryFilter(x => x.DeletedAt == null);
    }
}
