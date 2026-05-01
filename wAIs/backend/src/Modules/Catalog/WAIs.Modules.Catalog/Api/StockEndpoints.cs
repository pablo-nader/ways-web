using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Catalog.Application.Stocks;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Api;

internal static class StockEndpoints
{
    public static IEndpointRouteBuilder MapStock(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder g = endpoints.MapGroup("/api/catalog/clients/{clientId:guid}/stock").WithTags("Catalog/Stock");

        g.MapGet("", async (Guid clientId, IMediator mediator,
            Guid? branchId = null, bool onlyBelowMinimum = false, int page = 1, int pageSize = 50) =>
            Results.Ok(await mediator.Send(new ListStockQuery(clientId, branchId, onlyBelowMinimum, page, pageSize))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPost("/adjust", async (Guid clientId, AdjustStockBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new AdjustStockCommand(body.ProductId, body.BranchId, body.Quantity, body.MovementType, body.Notes))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapGet("/movements/{productId:guid}", async (Guid clientId, Guid productId, IMediator mediator,
            Guid? branchId = null, int page = 1, int pageSize = 50) =>
            Results.Ok(await mediator.Send(new ListStockMovementsQuery(productId, branchId, page, pageSize))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        return endpoints;
    }
}

internal sealed record AdjustStockBody(Guid ProductId, Guid BranchId, decimal Quantity, MovementType MovementType, string? Notes);
