using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;
using WAIs.Modules.Identity.Infrastructure.Persistence;
using Xunit;

namespace WAIs.IntegrationTests;

public sealed class PostgresFixture : IAsyncLifetime
{
    public PostgreSqlContainer? Container { get; private set; }

    public bool IsAvailable { get; private set; }

    public async Task InitializeAsync()
    {
        try
        {
            Container = new PostgreSqlBuilder()
                .WithImage("postgres:16-alpine")
                .WithDatabase("wais_test")
                .WithUsername("wais")
                .WithPassword("wais_test")
                .Build();
            await Container.StartAsync();
            IsAvailable = true;
        }
        catch (Exception)
        {
            IsAvailable = false;
        }
    }

    public async Task DisposeAsync()
    {
        if (Container is null)
        {
            return;
        }

        try
        {
            await Container.DisposeAsync();
        }
        catch
        {
            // best-effort cleanup
        }
    }
}

public sealed class IdentityWebAppFactory(PostgresFixture fixture) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration(cfg =>
        {
            cfg.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:Postgres"] = fixture.Container?.GetConnectionString() ?? "Host=invalid",
                ["Jwt:Secret"] = "integration-test-secret-which-must-be-32-or-more-chars",
                ["Jwt:Issuer"] = "wais-test",
                ["Jwt:Audience"] = "wais-test",
                ["Jwt:AccessTokenExpirationMinutes"] = "5",
                ["Jwt:RefreshTokenExpirationDays"] = "1",
            });
        });

        builder.ConfigureServices(services =>
        {
            using ServiceProvider sp = services.BuildServiceProvider();
            using IServiceScope scope = sp.CreateScope();
            IdentityDbContext db = scope.ServiceProvider.GetRequiredService<IdentityDbContext>();
            db.Database.Migrate();
        });
    }
}
