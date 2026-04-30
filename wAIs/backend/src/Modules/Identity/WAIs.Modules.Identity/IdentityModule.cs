using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WAIs.Shared.Abstractions.Modules;

namespace WAIs.Modules.Identity;

public sealed class IdentityModule : IModule
{
    public string Name => "identity";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder group = endpoints.MapGroup("/api/identity").WithTags("Identity");
        group.MapGet("/health", () => Results.Ok(new { module = "identity", status = "ok" }));
    }
}

public static class IdentityModuleExtensions
{
    /// <summary>Registers Identity module services into the DI container.</summary>
    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        IdentityModule module = new();
        module.Register(services, configuration);
        services.AddSingleton<IModule>(module);
        return services;
    }
}
