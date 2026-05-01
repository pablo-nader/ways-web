using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Contacts.Domain;
using WAIs.Modules.Contacts.Infrastructure.Persistence.Configurations;

namespace WAIs.Modules.Contacts.Infrastructure.Persistence;

internal sealed class ContactsDbContext(DbContextOptions<ContactsDbContext> options) : DbContext(options)
{
    public const string SchemaName = "contacts";

    public DbSet<PaymentTerm> PaymentTerms => Set<PaymentTerm>();
    public DbSet<CustomerCategory> CustomerCategories => Set<CustomerCategory>();
    public DbSet<Contact> Contacts => Set<Contact>();
    public DbSet<CustomerExtension> CustomerExtensions => Set<CustomerExtension>();
    public DbSet<SupplierExtension> SupplierExtensions => Set<SupplierExtension>();
    public DbSet<ContactPerson> ContactPersons => Set<ContactPerson>();
    public DbSet<SupplierPaymentAccount> SupplierPaymentAccounts => Set<SupplierPaymentAccount>();
    public DbSet<ProductSupplier> ProductSuppliers => Set<ProductSupplier>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(SchemaName);
        modelBuilder.ApplyConfiguration(new PaymentTermConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerCategoryConfiguration());
        modelBuilder.ApplyConfiguration(new ContactConfiguration());
        modelBuilder.ApplyConfiguration(new CustomerExtensionConfiguration());
        modelBuilder.ApplyConfiguration(new SupplierExtensionConfiguration());
        modelBuilder.ApplyConfiguration(new ContactPersonConfiguration());
        modelBuilder.ApplyConfiguration(new SupplierPaymentAccountConfiguration());
        modelBuilder.ApplyConfiguration(new ProductSupplierConfiguration());
    }
}
