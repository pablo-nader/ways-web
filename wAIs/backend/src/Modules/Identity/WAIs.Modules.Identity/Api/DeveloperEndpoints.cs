using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Identity.Application.Developer.Branches;
using WAIs.Modules.Identity.Application.Developer.ClientAdmins;
using WAIs.Modules.Identity.Application.Developer.Clients;
using WAIs.Modules.Identity.Application.Developer.Companies;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Identity.Api;

internal static class DeveloperEndpoints
{
    public static IEndpointRouteBuilder MapDeveloperEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder g = endpoints
            .MapGroup("/api/identity/developer")
            .WithTags("Identity.Developer")
            .RequireAuthorization(IdentityPolicies.DeveloperOnly);

        g.MapGet("/clients", async (IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new GetClientsQuery(), ct)));

        g.MapPost("/clients", async (CreateClientRequest body, IMediator m, CancellationToken ct) =>
        {
            ClientDto created = await m.Send(new CreateClientCommand(body.Name), ct);
            return Results.Created($"/api/identity/developer/clients/{created.Id}", created);
        });

        g.MapGet("/clients/{id:guid}", async (Guid id, IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new GetClientDetailQuery(id), ct)));

        g.MapPut("/clients/{id:guid}", async (Guid id, UpdateClientRequest body, IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new UpdateClientCommand(id, body.Name), ct)));

        g.MapPost("/clients/{id:guid}/active",
            async (Guid id, SetActiveRequest body, IMediator m, CancellationToken ct) =>
                Results.Ok(await m.Send(new SetClientActiveCommand(id, body.IsActive), ct)));

        g.MapGet("/clients/{clientId:guid}/companies",
            async (Guid clientId, IMediator m, CancellationToken ct) =>
                Results.Ok(await m.Send(new GetCompaniesByClientQuery(clientId), ct)));

        g.MapPost("/clients/{clientId:guid}/companies",
            async (Guid clientId, CreateCompanyRequest body, IMediator m, CancellationToken ct) =>
        {
            CompanyDto created = await m.Send(
                new CreateCompanyCommand(clientId, body.Name, body.TaxId), ct);
            return Results.Created(
                $"/api/identity/developer/clients/{clientId}/companies/{created.Id}", created);
        });

        g.MapPut("/companies/{id:guid}",
            async (Guid id, UpdateCompanyRequest body, IMediator m, CancellationToken ct) =>
                Results.Ok(await m.Send(new UpdateCompanyCommand(id, body.Name, body.TaxId), ct)));

        g.MapPost("/companies/{id:guid}/active",
            async (Guid id, SetActiveRequest body, IMediator m, CancellationToken ct) =>
                Results.Ok(await m.Send(new SetCompanyActiveCommand(id, body.IsActive), ct)));

        g.MapGet("/companies/{companyId:guid}/branches",
            async (Guid companyId, IMediator m, CancellationToken ct) =>
                Results.Ok(await m.Send(new GetBranchesByCompanyQuery(companyId), ct)));

        g.MapPost("/companies/{companyId:guid}/branches",
            async (Guid companyId, CreateBranchRequest body, IMediator m, CancellationToken ct) =>
        {
            BranchDto created = await m.Send(
                new CreateBranchCommand(companyId, body.Name, body.Address), ct);
            return Results.Created(
                $"/api/identity/developer/companies/{companyId}/branches/{created.Id}", created);
        });

        g.MapPut("/branches/{id:guid}",
            async (Guid id, UpdateBranchRequest body, IMediator m, CancellationToken ct) =>
                Results.Ok(await m.Send(new UpdateBranchCommand(id, body.Name, body.Address), ct)));

        g.MapPost("/branches/{id:guid}/active",
            async (Guid id, SetActiveRequest body, IMediator m, CancellationToken ct) =>
                Results.Ok(await m.Send(new SetBranchActiveCommand(id, body.IsActive), ct)));

        g.MapGet("/clients/{clientId:guid}/admins",
            async (Guid clientId, IMediator m, CancellationToken ct) =>
                Results.Ok(await m.Send(new GetClientAdminsQuery(clientId), ct)));

        g.MapPost("/clients/{clientId:guid}/admins",
            async (Guid clientId, AssignAdminRequest body, IMediator m, CancellationToken ct) =>
                Results.Ok(await m.Send(new AssignClientAdminCommand(clientId, body.UserId), ct)));

        g.MapDelete("/clients/{clientId:guid}/admins/{userId:guid}",
            async (Guid clientId, Guid userId, IMediator m, CancellationToken ct) =>
        {
            await m.Send(new RevokeClientAdminCommand(clientId, userId), ct);
            return Results.NoContent();
        });

        g.MapGet("/users", async (string? q, IMediator m, CancellationToken ct) =>
            Results.Ok(await m.Send(new SearchUsersQuery(q), ct)));

        return endpoints;
    }
}

internal sealed record CreateClientRequest(string Name);
internal sealed record UpdateClientRequest(string Name);
internal sealed record SetActiveRequest(bool IsActive);
internal sealed record CreateCompanyRequest(string Name, string? TaxId);
internal sealed record UpdateCompanyRequest(string Name, string? TaxId);
internal sealed record CreateBranchRequest(string Name, string? Address);
internal sealed record UpdateBranchRequest(string Name, string? Address);
internal sealed record AssignAdminRequest(Guid UserId);
