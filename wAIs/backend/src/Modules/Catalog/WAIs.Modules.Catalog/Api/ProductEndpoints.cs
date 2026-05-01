using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Catalog.Application.Products;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Api;

internal static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProducts(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder g = endpoints.MapGroup("/api/catalog/clients/{clientId:guid}/products").WithTags("Catalog/Products");

        g.MapGet("", async (Guid clientId, IMediator mediator,
            string? search = null, Guid? brandId = null, Guid? groupId = null,
            Guid? businessUnitId = null, bool includeInactive = false, int page = 1, int pageSize = 50) =>
            Results.Ok(await mediator.Send(new ListProductsQuery(
                clientId, search, brandId, groupId, businessUnitId, includeInactive, page, pageSize))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapGet("{id:guid}", async (Guid clientId, Guid id, IMediator mediator) =>
            Results.Ok(await mediator.Send(new GetProductQuery(id))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPost("", async (Guid clientId, CreateProductBody body, IMediator mediator) =>
        {
            CreateProductCommand cmd = new(
                clientId, body.Code, body.Name, body.Description, body.ImageUrl,
                body.UnitOfMeasureId, body.PresentationId, body.QuantityPerPresentation,
                body.BusinessUnitId, body.TaxRateId, body.TracksStock, body.IsWeightVariable,
                body.MinimumStock, body.MinimumOrderQuantity,
                body.BrandIds ?? [], body.GroupIds ?? [],
                (body.Barcodes ?? []).Select(b => new NewBarcode(b.Barcode, b.BarcodeType, b.IsPrimary)).ToArray(),
                body.InitialPrice);
            return Results.Ok(await mediator.Send(cmd));
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPut("{id:guid}", async (Guid clientId, Guid id, UpdateProductBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdateProductCommand(
                id, body.Name, body.Description, body.ImageUrl,
                body.UnitOfMeasureId, body.PresentationId, body.QuantityPerPresentation,
                body.BusinessUnitId, body.TaxRateId, body.IsActive, body.TracksStock, body.IsWeightVariable,
                body.MinimumStock, body.MinimumOrderQuantity,
                body.BrandIds ?? [], body.GroupIds ?? []))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapDelete("{id:guid}", async (Guid clientId, Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteProductCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPost("{id:guid}/barcodes", async (Guid clientId, Guid id, AddBarcodeBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new AddBarcodeCommand(id, body.Barcode, body.BarcodeType, body.IsPrimary))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapDelete("{id:guid}/barcodes/{barcodeId:guid}", async (Guid clientId, Guid id, Guid barcodeId, IMediator mediator) =>
        {
            await mediator.Send(new RemoveBarcodeCommand(barcodeId));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPut("{id:guid}/availability", async (Guid clientId, Guid id, AvailabilityBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new SetAvailabilityCommand(id, body.CompanyIds ?? [], body.BranchIds ?? []))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        endpoints.MapGet("/api/catalog/products/by-barcode/{barcode}", async (string barcode, IMediator mediator) =>
            Results.Ok(await mediator.Send(new GetProductByBarcodeQuery(barcode))))
            .WithTags("Catalog/Products")
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        return endpoints;
    }
}

internal sealed record CreateProductBody(
    string Code,
    string Name,
    string? Description,
    string? ImageUrl,
    Guid UnitOfMeasureId,
    Guid PresentationId,
    decimal QuantityPerPresentation,
    Guid BusinessUnitId,
    Guid TaxRateId,
    bool TracksStock,
    bool IsWeightVariable,
    decimal MinimumStock,
    decimal MinimumOrderQuantity,
    IReadOnlyList<Guid>? BrandIds,
    IReadOnlyList<Guid>? GroupIds,
    IReadOnlyList<BarcodeBody>? Barcodes,
    decimal InitialPrice);

internal sealed record UpdateProductBody(
    string Name,
    string? Description,
    string? ImageUrl,
    Guid UnitOfMeasureId,
    Guid PresentationId,
    decimal QuantityPerPresentation,
    Guid BusinessUnitId,
    Guid TaxRateId,
    bool IsActive,
    bool TracksStock,
    bool IsWeightVariable,
    decimal MinimumStock,
    decimal MinimumOrderQuantity,
    IReadOnlyList<Guid>? BrandIds,
    IReadOnlyList<Guid>? GroupIds);

internal sealed record BarcodeBody(string Barcode, BarcodeType BarcodeType, bool IsPrimary);
internal sealed record AddBarcodeBody(string Barcode, BarcodeType BarcodeType, bool IsPrimary);
internal sealed record AvailabilityBody(IReadOnlyList<Guid>? CompanyIds, IReadOnlyList<Guid>? BranchIds);
