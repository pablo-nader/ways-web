using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Contacts.Application.Products;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Contacts.Api;

internal static class ProductSupplierEndpoints
{
    public static IEndpointRouteBuilder MapProductSuppliers(this IEndpointRouteBuilder endpoints)
    {
        // suppliers attached to a product
        RouteGroupBuilder p = endpoints.MapGroup("/api/contacts/clients/{clientId:guid}/products/{productId:guid}/suppliers").WithTags("Contacts/ProductSuppliers");
        p.MapGet("", async (Guid clientId, Guid productId, IMediator mediator) =>
            Results.Ok(await mediator.Send(new ListSuppliersForProductQuery(clientId, productId))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        p.MapPut("{supplierId:guid}", async (Guid clientId, Guid productId, Guid supplierId, UpsertProductSupplierBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpsertProductSupplierCommand(
                clientId, productId, supplierId, body.SupplierProductCode, body.CostPrice, body.IsPreferred,
                body.LeadTimeDays, body.LastPurchaseDate, body.Notes))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        p.MapDelete("{supplierId:guid}", async (Guid clientId, Guid productId, Guid supplierId, IMediator mediator) =>
        {
            await mediator.Send(new RemoveProductSupplierCommand(productId, supplierId));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        // products attached to a supplier
        RouteGroupBuilder s = endpoints.MapGroup("/api/contacts/clients/{clientId:guid}/contacts/{contactId:guid}/products").WithTags("Contacts/SupplierProducts");
        s.MapGet("", async (Guid clientId, Guid contactId, IMediator mediator) =>
            Results.Ok(await mediator.Send(new ListProductsForSupplierQuery(clientId, contactId))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        return endpoints;
    }
}

internal sealed record UpsertProductSupplierBody(
    string? SupplierProductCode,
    decimal? CostPrice,
    bool IsPreferred,
    int? LeadTimeDays,
    DateTime? LastPurchaseDate,
    string? Notes);
