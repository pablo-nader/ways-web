using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Identity.Application.ClientAdmin;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Identity.Api;

internal static class ClientAdminEndpoints
{
    public static IEndpointRouteBuilder MapClientAdminEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder g = endpoints
            .MapGroup("/api/identity/admin/clients/{clientId:guid}")
            .WithTags("Identity.ClientAdmin")
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapGet("/users", async (Guid clientId, IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new GetMyClientUsersQuery(clientId), ct)));

        g.MapPost("/users", async (
                Guid clientId, CreateClientUserRequest body, IMediator m, CancellationToken ct) =>
        {
            var dto = await m.Send(new CreateUserForClientCommand(
                clientId, body.Email, body.FullName, body.Password, body.BranchId, body.Role), ct);
            return Results.Created($"/api/identity/admin/clients/{clientId}/users/{dto.Id}", dto);
        });

        g.MapPost("/users/{userId:guid}/branch-roles", async (
                Guid clientId, Guid userId, AssignBranchRoleRequest body, IMediator m, CancellationToken ct) =>
        {
            await m.Send(new AssignBranchRoleCommand(clientId, userId, body.BranchId, body.Role), ct);
            return Results.NoContent();
        });

        g.MapDelete("/users/{userId:guid}/branch-roles/{branchId:guid}", async (
                Guid clientId, Guid userId, Guid branchId, IMediator m, CancellationToken ct) =>
        {
            await m.Send(new RevokeBranchRoleCommand(clientId, userId, branchId), ct);
            return Results.NoContent();
        });

        g.MapPost("/users/{userId:guid}/active", async (
                Guid clientId, Guid userId, SetActiveRequest body, IMediator m, CancellationToken ct) =>
        {
            await m.Send(new SetClientUserActiveCommand(clientId, userId, body.IsActive), ct);
            return Results.NoContent();
        });

        return endpoints;
    }
}

internal sealed record CreateClientUserRequest(
    string Email,
    string FullName,
    string Password,
    Guid BranchId,
    Role Role);

internal sealed record AssignBranchRoleRequest(Guid BranchId, Role Role);
