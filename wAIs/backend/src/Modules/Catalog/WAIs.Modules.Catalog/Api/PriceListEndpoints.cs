using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Catalog.Application.PriceLists;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Api;

internal static class PriceListEndpoints
{
    public static IEndpointRouteBuilder MapPriceLists(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder lists = endpoints.MapGroup("/api/catalog/clients/{clientId:guid}/price-lists").WithTags("Catalog/PriceLists");
        lists.MapGet("", async (Guid clientId, IMediator mediator, bool includeInactive = false) =>
            Results.Ok(await mediator.Send(new ListPriceListsQuery(clientId, includeInactive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        lists.MapPost("", async (Guid clientId, CreatePriceListBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new CreatePriceListCommand(
                clientId, body.Code, body.Name, body.IsDefault, body.DefaultMarginPercent, body.RoundingAmount))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        lists.MapPut("{id:guid}", async (Guid clientId, Guid id, UpdatePriceListBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdatePriceListCommand(
                id, body.Name, body.IsDefault, body.DefaultMarginPercent, body.RoundingAmount, body.IsActive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        lists.MapDelete("{id:guid}", async (Guid clientId, Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeletePriceListCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        RouteGroupBuilder items = endpoints.MapGroup("/api/catalog/price-lists/{priceListId:guid}/items").WithTags("Catalog/PriceListItems");
        items.MapGet("", async (Guid priceListId, IMediator mediator) =>
            Results.Ok(await mediator.Send(new ListPriceItemsQuery(priceListId))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        items.MapPut("", async (Guid priceListId, SetPriceBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new SetPriceCommand(priceListId, body.ProductId, body.BranchId, body.Price))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        return endpoints;
    }
}

internal sealed record CreatePriceListBody(string Code, string Name, bool IsDefault, decimal DefaultMarginPercent, decimal? RoundingAmount);
internal sealed record UpdatePriceListBody(string Name, bool IsDefault, decimal DefaultMarginPercent, decimal? RoundingAmount, bool IsActive);
internal sealed record SetPriceBody(Guid ProductId, Guid? BranchId, decimal Price);
