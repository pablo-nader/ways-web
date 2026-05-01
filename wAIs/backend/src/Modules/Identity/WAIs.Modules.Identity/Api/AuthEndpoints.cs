using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Identity.Application;
using WAIs.Modules.Identity.Application.Auth.ForgotPassword;
using WAIs.Modules.Identity.Application.Auth.Login;
using WAIs.Modules.Identity.Application.Auth.Logout;
using WAIs.Modules.Identity.Application.Auth.Me;
using WAIs.Modules.Identity.Application.Auth.Refresh;
using WAIs.Modules.Identity.Application.Auth.Register;
using WAIs.Modules.Identity.Application.Auth.ResetPassword;
using WAIs.Modules.Identity.Application.Auth.SelectAdminContext;
using WAIs.Modules.Identity.Application.Auth.SelectBranch;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Identity.Api;

internal static class AuthEndpoints
{
    private const string RefreshCookie = "wais_refresh";

    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder g = endpoints.MapGroup("/api/identity/auth").WithTags("Identity.Auth");

        g.MapPost("/login", async (LoginRequest body, IMediator mediator, HttpContext ctx, CancellationToken ct) =>
        {
            LoginResult result = await mediator.Send(new LoginCommand(body.Email, body.Password), ct);
            WriteRefreshCookie(ctx, result.RefreshToken, result.RefreshTokenExpiresAt);
            return Results.Ok(result.Response);
        });

        g.MapPost("/register", async (RegisterRequest body, IMediator mediator, CancellationToken ct) =>
        {
            MeResponse me = await mediator.Send(
                new RegisterCommand(body.Email, body.Password, body.FullName), ct);
            return Results.Created($"/api/identity/users/{me.UserId}", me);
        });

        g.MapPost("/refresh", async (HttpContext ctx, IMediator mediator, CancellationToken ct) =>
        {
            string? token = ctx.Request.Cookies[RefreshCookie];
            if (string.IsNullOrWhiteSpace(token))
            {
                throw IdentityErrors.InvalidRefreshToken();
            }

            Guid? branchId = TryParse(ctx.Request.Headers["X-Selected-Branch"].ToString());
            Guid? adminClientId = TryParse(ctx.Request.Headers["X-Admin-Client"].ToString());
            RefreshResult result = await mediator.Send(new RefreshCommand(token, branchId, adminClientId), ct);
            WriteRefreshCookie(ctx, result.NewRefreshToken, result.ExpiresAt);
            return Results.Ok(result.Response);
        });

        g.MapPost("/logout", async (HttpContext ctx, IMediator mediator, CancellationToken ct) =>
        {
            string? token = ctx.Request.Cookies[RefreshCookie];
            await mediator.Send(new LogoutCommand(token), ct);
            ClearRefreshCookie(ctx);
            return Results.NoContent();
        });

        g.MapPost("/forgot-password",
            async (ForgotPasswordRequest body, IMediator mediator, CancellationToken ct) =>
        {
            await mediator.Send(new ForgotPasswordCommand(body.Email), ct);
            return Results.Accepted();
        });

        g.MapPost("/reset-password",
            async (ResetPasswordRequest body, IMediator mediator, CancellationToken ct) =>
        {
            await mediator.Send(new ResetPasswordCommand(body.Email, body.Token, body.NewPassword), ct);
            return Results.NoContent();
        });

        g.MapPost("/select-branch", async (
                SelectBranchRequest body,
                ICurrentUserAccessor current,
                HttpContext ctx,
                IMediator mediator,
                CancellationToken ct) =>
        {
            Guid userId = current.UserId ?? throw IdentityErrors.Forbidden();
            string? refresh = ctx.Request.Cookies[RefreshCookie];
            SelectBranchResult result = await mediator.Send(
                new SelectBranchCommand(userId, body.BranchId, refresh), ct);
            if (result.NewRefreshToken is not null && result.RefreshExpiresAt.HasValue)
            {
                WriteRefreshCookie(ctx, result.NewRefreshToken, result.RefreshExpiresAt.Value);
            }
            return Results.Ok(result.Response);
        }).RequireAuthorization(IdentityPolicies.AnyAuthenticated);

        g.MapPost("/select-admin-context", async (
                SelectAdminContextRequest body,
                ICurrentUserAccessor current,
                IMediator mediator,
                CancellationToken ct) =>
        {
            Guid userId = current.UserId ?? throw IdentityErrors.Forbidden();
            LoginResponse response = await mediator.Send(
                new SelectAdminContextCommand(userId, body.ClientId), ct);
            return Results.Ok(response);
        }).RequireAuthorization(IdentityPolicies.AnyAuthenticated);

        endpoints.MapGet("/api/identity/me", async (
                ICurrentUserAccessor current,
                IMediator mediator,
                CancellationToken ct) =>
        {
            Guid userId = current.UserId ?? throw IdentityErrors.Forbidden();
            MeResponse me = await mediator.Send(
                new GetMeQuery(userId, current.BranchId, current.AdminClientId), ct);
            return Results.Ok(me);
        }).WithTags("Identity.Auth").RequireAuthorization(IdentityPolicies.AnyAuthenticated);

        return endpoints;
    }

    private static Guid? TryParse(string value)
    {
        return Guid.TryParse(value, out Guid id) ? id : null;
    }

    private static void WriteRefreshCookie(HttpContext ctx, string token, DateTime expires)
    {
        ctx.Response.Cookies.Append(RefreshCookie, token, new CookieOptions
        {
            HttpOnly = true,
            Secure = ctx.Request.IsHttps,
            SameSite = SameSiteMode.Lax,
            Expires = expires,
            Path = "/api/identity",
        });
    }

    private static void ClearRefreshCookie(HttpContext ctx)
    {
        ctx.Response.Cookies.Delete(RefreshCookie, new CookieOptions
        {
            Path = "/api/identity",
        });
    }
}

internal sealed record LoginRequest(string Email, string Password);
internal sealed record RegisterRequest(string Email, string Password, string FullName);
internal sealed record ForgotPasswordRequest(string Email);
internal sealed record ResetPasswordRequest(string Email, string Token, string NewPassword);
internal sealed record SelectBranchRequest(Guid BranchId);
internal sealed record SelectAdminContextRequest(Guid ClientId);
