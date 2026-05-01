using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using WAIs.Modules.Identity.Domain;

namespace WAIs.Modules.Identity.Infrastructure.Auth;

/// <summary>Provides claim-based access to the current authenticated user.</summary>
public interface ICurrentUserAccessor
{
    /// <summary>Authenticated user id, when present.</summary>
    Guid? UserId { get; }

    /// <summary>Email claim.</summary>
    string? Email { get; }

    /// <summary>Primary role claim.</summary>
    Role? PrimaryRole { get; }

    /// <summary>Selected branch id (if user picked one).</summary>
    Guid? BranchId { get; }

    /// <summary>Selected admin client id (when acting as a developer/admin scope).</summary>
    Guid? AdminClientId { get; }

    /// <summary>True when the primary role is Developer.</summary>
    bool IsDeveloper { get; }
}

internal sealed class CurrentUserAccessor(IHttpContextAccessor accessor) : ICurrentUserAccessor
{
    public Guid? UserId => GetGuid(IdentityClaims.UserId);

    public string? Email => GetString(IdentityClaims.Email);

    public Role? PrimaryRole
    {
        get
        {
            string? value = GetString(IdentityClaims.Role);
            return Enum.TryParse(value, out Role role) ? role : null;
        }
    }

    public Guid? BranchId => GetGuid(IdentityClaims.BranchId);

    public Guid? AdminClientId => GetGuid(IdentityClaims.AdminClientId);

    public bool IsDeveloper => PrimaryRole == Role.Developer;

    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    private string? GetString(string type)
    {
        return Principal?.FindFirst(type)?.Value;
    }

    private Guid? GetGuid(string type)
    {
        string? value = GetString(type);
        return Guid.TryParse(value, out Guid id) ? id : null;
    }
}

/// <summary>Authorization policy names exposed by the Identity module.</summary>
public static class IdentityPolicies
{
    /// <summary>Requires only an authenticated principal.</summary>
    public const string AnyAuthenticated = "AnyAuthenticated";

    /// <summary>Requires Developer role claim.</summary>
    public const string DeveloperOnly = "DeveloperOnly";

    /// <summary>Requires Developer or ClientAdmin role claim.</summary>
    public const string ClientAdminOrDeveloper = "ClientAdminOrDeveloper";
}
