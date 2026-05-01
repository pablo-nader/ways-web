using System.Text;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using WAIs.Modules.Identity.Api;
using WAIs.Modules.Identity.Application;
using WAIs.Modules.Identity.Application.Auth;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Email;
using WAIs.Modules.Identity.Infrastructure.Persistence;
using WAIs.Shared.Abstractions.Modules;

namespace WAIs.Modules.Identity;

/// <summary>Identity module: authentication, authorization and tenancy.</summary>
public sealed class IdentityModule : IModule
{
    /// <inheritdoc />
    public string Name => "identity";

    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();

        services.AddDbContext<IdentityDbContext>(opts =>
            opts.UseNpgsql(configuration.GetConnectionString("Postgres")));

        services.Configure<JwtSettings>(configuration.GetSection("Jwt"));

        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IJwtService, JwtService>();
        services.AddScoped<IUserContextQueryService, UserContextQueryService>();
        services.AddScoped<ICurrentUserAccessor, CurrentUserAccessor>();
        services.AddScoped<IEmailService, LoggingEmailService>();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(IdentityModule).Assembly));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddValidatorsFromAssembly(typeof(IdentityModule).Assembly);

        JwtSettings settings = new();
        configuration.GetSection("Jwt").Bind(settings);
        string secret = string.IsNullOrWhiteSpace(settings.Secret)
            ? "dev-only-insecure-secret-please-replace-32+chars-please"
            : settings.Secret;

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.RequireHttpsMetadata = false;
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = settings.Issuer,
                    ValidAudience = settings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),
                    NameClaimType = IdentityClaims.Email,
                    RoleClaimType = IdentityClaims.Role,
                };
            });

        services.AddAuthorizationBuilder()
            .AddPolicy(IdentityPolicies.AnyAuthenticated, p => p.RequireAuthenticatedUser())
            .AddPolicy(IdentityPolicies.DeveloperOnly, p => p
                .RequireAuthenticatedUser()
                .RequireClaim(IdentityClaims.Role, nameof(Domain.Role.Developer)))
            .AddPolicy(IdentityPolicies.ClientAdminOrDeveloper, p => p
                .RequireAuthenticatedUser()
                .RequireAssertion(ctx =>
                    ctx.User.HasClaim(IdentityClaims.Role, nameof(Domain.Role.Developer)) ||
                    ctx.User.HasClaim(IdentityClaims.Role, nameof(Domain.Role.ClientAdmin))));
    }

    /// <inheritdoc />
    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/identity/health",
                () => Results.Ok(new { module = "identity", status = "ok" }))
            .WithTags("Identity");

        endpoints.MapAuthEndpoints();
        endpoints.MapDeveloperEndpoints();
        endpoints.MapClientAdminEndpoints();
    }
}

/// <summary>DI helpers for hosting the Identity module.</summary>
public static class IdentityModuleExtensions
{
    /// <summary>Registers the Identity module services into the DI container.</summary>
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
