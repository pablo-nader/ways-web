using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WAIs.Modules.Catalog.Api;
using WAIs.Modules.Catalog.Application;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Shared.Abstractions.Modules;

namespace WAIs.Modules.Catalog;

/// <summary>Catalog module: products, brands, groups, price lists and stock.</summary>
public sealed class CatalogModule : IModule
{
    /// <inheritdoc />
    public string Name => "catalog";

    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CatalogDbContext>(opts =>
            opts.UseNpgsql(configuration.GetConnectionString("Postgres")));

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CatalogModule).Assembly));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddValidatorsFromAssembly(typeof(CatalogModule).Assembly);
    }

    /// <inheritdoc />
    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/catalog/health", () => Results.Ok(new { module = "catalog", status = "ok" }))
            .WithTags("Catalog");
        endpoints.MapGlobalPadrones();
        endpoints.MapClientPadrones();
        endpoints.MapPriceLists();
        endpoints.MapProducts();
        endpoints.MapStock();
    }
}

/// <summary>DI helpers for hosting the Catalog module.</summary>
public static class CatalogModuleExtensions
{
    /// <summary>Registers Catalog module services into the DI container.</summary>
    public static IServiceCollection AddCatalogModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        CatalogModule module = new();
        module.Register(services, configuration);
        services.AddSingleton<IModule>(module);
        return services;
    }
}
