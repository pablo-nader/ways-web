using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WAIs.Modules.Contacts.Infrastructure.Persistence;

internal sealed class ContactsDbContextDesignTimeFactory : IDesignTimeDbContextFactory<ContactsDbContext>
{
    public ContactsDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<ContactsDbContext> options = new();
        string connection = Environment.GetEnvironmentVariable("WAIS_POSTGRES")
            ?? "Host=localhost;Port=5432;Database=wais;Username=wais;Password=wais_dev_password";
        options.UseNpgsql(connection, b => b.MigrationsHistoryTable("__EFMigrationsHistory", ContactsDbContext.SchemaName));
        return new ContactsDbContext(options.Options);
    }
}
