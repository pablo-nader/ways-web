using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace WAIs.Shared.Abstractions.Modules;

/// <summary>
/// Contract every module must implement to be wired up by the API host.
/// The host discovers modules and calls <see cref="Register"/> at startup.
/// </summary>
public interface IModule
{
    /// <summary>Unique slug, e.g. "identity", "catalog".</summary>
    string Name { get; }

    /// <summary>Register services and configuration.</summary>
    void Register(IServiceCollection services, IConfiguration configuration);

    /// <summary>Map HTTP endpoints under a versioned prefix.</summary>
    void MapEndpoints(IEndpointRouteBuilder endpoints);
}
