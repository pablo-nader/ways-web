using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WAIs.Shared.Abstractions.Modules;

namespace WAIs.Modules.Catalog;

public sealed class CatalogModule : IModule
{
    public string Name => "catalog";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        // TODO: register Catalog services.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/catalog").WithTags("Catalog");
        group.MapGet("/health", () => Results.Ok(new { module = "catalog", status = "ok" }));
    }
}

public static class CatalogModuleExtensions
{
    public static IServiceCollection AddCatalogModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var module = new CatalogModule();
        module.Register(services, configuration);
        services.AddSingleton<IModule>(module);
        return services;
    }
}
