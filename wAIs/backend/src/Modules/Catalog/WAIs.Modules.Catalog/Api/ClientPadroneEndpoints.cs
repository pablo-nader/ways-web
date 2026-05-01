using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Catalog.Application.ClientPadrones;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Api;

internal static class ClientPadroneEndpoints
{
    public static IEndpointRouteBuilder MapClientPadrones(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder brands = endpoints.MapGroup("/api/catalog/clients/{clientId:guid}/brands").WithTags("Catalog/Brands");
        brands.MapGet("", async (Guid clientId, IMediator mediator, bool includeInactive = false) =>
            Results.Ok(await mediator.Send(new ListBrandsQuery(clientId, includeInactive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        brands.MapPost("", async (Guid clientId, CreateBrandBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new CreateBrandCommand(clientId, body.Code, body.Name))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        brands.MapPut("{id:guid}", async (Guid clientId, Guid id, UpdateBrandBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdateBrandCommand(id, body.Name, body.IsActive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        brands.MapDelete("{id:guid}", async (Guid clientId, Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteBrandCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        RouteGroupBuilder bus = endpoints.MapGroup("/api/catalog/clients/{clientId:guid}/business-units").WithTags("Catalog/BusinessUnits");
        bus.MapGet("", async (Guid clientId, IMediator mediator, bool includeInactive = false) =>
            Results.Ok(await mediator.Send(new ListBusinessUnitsQuery(clientId, includeInactive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        bus.MapPost("", async (Guid clientId, CreateBusinessUnitBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new CreateBusinessUnitCommand(clientId, body.Code, body.Name))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        bus.MapPut("{id:guid}", async (Guid clientId, Guid id, UpdateBusinessUnitBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdateBusinessUnitCommand(id, body.Name, body.IsActive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        bus.MapDelete("{id:guid}", async (Guid clientId, Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteBusinessUnitCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        RouteGroupBuilder groups = endpoints.MapGroup("/api/catalog/clients/{clientId:guid}/groups").WithTags("Catalog/Groups");
        groups.MapGet("", async (Guid clientId, IMediator mediator, bool includeInactive = false) =>
            Results.Ok(await mediator.Send(new ListGroupsQuery(clientId, includeInactive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        groups.MapPost("", async (Guid clientId, CreateGroupBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new CreateGroupCommand(clientId, body.ParentGroupId, body.Code, body.Name))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        groups.MapPut("{id:guid}", async (Guid clientId, Guid id, UpdateGroupBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdateGroupCommand(id, body.ParentGroupId, body.Name, body.IsActive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        groups.MapDelete("{id:guid}", async (Guid clientId, Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteGroupCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        return endpoints;
    }
}

internal sealed record CreateBrandBody(string Code, string Name);
internal sealed record UpdateBrandBody(string Name, bool IsActive);
internal sealed record CreateBusinessUnitBody(string Code, string Name);
internal sealed record UpdateBusinessUnitBody(string Name, bool IsActive);
internal sealed record CreateGroupBody(Guid? ParentGroupId, string Code, string Name);
internal sealed record UpdateGroupBody(Guid? ParentGroupId, string Name, bool IsActive);
