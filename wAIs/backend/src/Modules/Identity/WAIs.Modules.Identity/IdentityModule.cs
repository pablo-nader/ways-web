using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WAIs.Shared.Abstractions.Modules;

namespace WAIs.Modules.Identity;

/// <summary>
/// Identity module entry point. The host wires this up via
/// <c>AddIdentityModule()</c> and <c>MapIdentityModule()</c>.
/// All other types in this assembly should remain <c>internal</c>.
/// </summary>
public sealed class IdentityModule : IModule
{
    public string Name => "identity";

    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        // TODO: register Identity services (DbContext, repositories, MediatR handlers...).
    }

    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        var group = endpoints.MapGroup("/api/identity").WithTags("Identity");
        group.MapGet("/health", () => Results.Ok(new { module = "identity", status = "ok" }));
    }
}

public static class IdentityModuleExtensions
{
    public static IServiceCollection AddIdentityModule(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var module = new IdentityModule();
        module.Register(services, configuration);
        services.AddSingleton<IModule>(module);
        return services;
    }
}
