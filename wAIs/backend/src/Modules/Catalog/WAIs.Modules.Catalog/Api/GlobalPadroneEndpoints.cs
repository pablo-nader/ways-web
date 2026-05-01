using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Catalog.Application.GlobalPadrones;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Api;

internal static class GlobalPadroneEndpoints
{
    public static IEndpointRouteBuilder MapGlobalPadrones(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder taxes = endpoints.MapGroup("/api/catalog/tax-rates").WithTags("Catalog/TaxRates");
        taxes.MapGet("", async (IMediator mediator, bool includeInactive = false) =>
            Results.Ok(await mediator.Send(new ListTaxRatesQuery(includeInactive))))
            .RequireAuthorization(IdentityPolicies.AnyAuthenticated);
        taxes.MapPost("", async (CreateTaxRateCommand cmd, IMediator mediator) =>
            Results.Ok(await mediator.Send(cmd)))
            .RequireAuthorization(IdentityPolicies.DeveloperOnly);
        taxes.MapPut("{id:guid}", async (Guid id, UpdateTaxRateBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdateTaxRateCommand(id, body.Name, body.Percentage, body.IsActive))))
            .RequireAuthorization(IdentityPolicies.DeveloperOnly);
        taxes.MapDelete("{id:guid}", async (Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteTaxRateCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.DeveloperOnly);

        RouteGroupBuilder uoms = endpoints.MapGroup("/api/catalog/uom").WithTags("Catalog/UnitOfMeasure");
        uoms.MapGet("", async (IMediator mediator, bool includeInactive = false) =>
            Results.Ok(await mediator.Send(new ListUomQuery(includeInactive))))
            .RequireAuthorization(IdentityPolicies.AnyAuthenticated);
        uoms.MapPost("", async (CreateUomCommand cmd, IMediator mediator) =>
            Results.Ok(await mediator.Send(cmd)))
            .RequireAuthorization(IdentityPolicies.DeveloperOnly);
        uoms.MapPut("{id:guid}", async (Guid id, UpdateUomBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdateUomCommand(id, body.Name, body.Abbreviation, body.IsActive))))
            .RequireAuthorization(IdentityPolicies.DeveloperOnly);
        uoms.MapDelete("{id:guid}", async (Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteUomCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.DeveloperOnly);

        RouteGroupBuilder pres = endpoints.MapGroup("/api/catalog/presentations").WithTags("Catalog/Presentations");
        pres.MapGet("", async (IMediator mediator, bool includeInactive = false) =>
            Results.Ok(await mediator.Send(new ListPresentationsQuery(includeInactive))))
            .RequireAuthorization(IdentityPolicies.AnyAuthenticated);
        pres.MapPost("", async (CreatePresentationCommand cmd, IMediator mediator) =>
            Results.Ok(await mediator.Send(cmd)))
            .RequireAuthorization(IdentityPolicies.DeveloperOnly);
        pres.MapPut("{id:guid}", async (Guid id, UpdatePresentationBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdatePresentationCommand(id, body.Name, body.IsActive))))
            .RequireAuthorization(IdentityPolicies.DeveloperOnly);
        pres.MapDelete("{id:guid}", async (Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeletePresentationCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.DeveloperOnly);

        return endpoints;
    }
}

internal sealed record UpdateTaxRateBody(string Name, decimal Percentage, bool IsActive);
internal sealed record UpdateUomBody(string Name, string Abbreviation, bool IsActive);
internal sealed record UpdatePresentationBody(string Name, bool IsActive);
