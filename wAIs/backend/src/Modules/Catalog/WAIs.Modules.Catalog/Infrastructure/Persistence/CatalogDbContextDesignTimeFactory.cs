using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace WAIs.Modules.Catalog.Infrastructure.Persistence;

internal sealed class CatalogDbContextDesignTimeFactory : IDesignTimeDbContextFactory<CatalogDbContext>
{
    public CatalogDbContext CreateDbContext(string[] args)
    {
        DbContextOptionsBuilder<CatalogDbContext> options = new();
        string connection = Environment.GetEnvironmentVariable("WAIS_POSTGRES")
            ?? "Host=localhost;Port=5432;Database=wais;Username=wais;Password=wais_dev_password";
        options.UseNpgsql(connection, b => b.MigrationsHistoryTable("__EFMigrationsHistory", CatalogDbContext.SchemaName));
        return new CatalogDbContext(options.Options);
    }
}
