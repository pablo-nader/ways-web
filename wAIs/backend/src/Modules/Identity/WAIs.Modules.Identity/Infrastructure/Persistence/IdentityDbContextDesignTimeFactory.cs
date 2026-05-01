using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WAIs.Modules.Identity.Infrastructure.Persistence;

internal sealed class IdentityDbContextDesignTimeFactory : IDesignTimeDbContextFactory<IdentityDbContext>
{
    public IdentityDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<IdentityDbContext> options = new();
        string connection = Environment.GetEnvironmentVariable("WAIS_POSTGRES")
            ?? "Host=localhost;Port=5432;Database=wais;Username=wais;Password=wais_dev_password";
        options.UseNpgsql(connection, b => b.MigrationsHistoryTable("__EFMigrationsHistory", IdentityDbContext.SchemaName));
        return new IdentityDbContext(options.Options);
    }
}
