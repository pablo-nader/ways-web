using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WAIs.Shared.Abstractions.Modules;

namespace WAIs.Modules.Sales;

public sealed class SalesModule : IModule
{
    public string Name => "sales";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        // TODO: register Sales services.
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder group = endpoints.MapGroup("/api/sales").WithTags("Sales");
        group.MapGet("/health", () => Results.Ok(new { module = "sales", status = "ok" }));
    }
}

public static class SalesModuleExtensions
{
    /// <summary>Registers Sales module services into the DI container.</summary>
    public static IServiceCollection AddSalesModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        SalesModule module = new();
        module.Register(services, configuration);
        services.AddSingleton<IModule>(module);
        return services;
    }
}
