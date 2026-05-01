using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Contacts.Application.Contacts;
using WAIs.Modules.Contacts.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Contacts.Api;

internal static class ContactEndpoints
{
    public static IEndpointRouteBuilder MapContacts(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder g = endpoints.MapGroup("/api/contacts/clients/{clientId:guid}/contacts").WithTags("Contacts/Contacts");

        g.MapGet("", async (
            Guid clientId,
            IMediator mediator,
            string? search = null,
            bool? isCustomer = null,
            bool? isSupplier = null,
            bool includeInactive = false,
            int page = 1,
            int pageSize = 50) =>
            Results.Ok(await mediator.Send(new ListContactsQuery(clientId, search, isCustomer, isSupplier, includeInactive, page, pageSize))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapGet("{id:guid}", async (Guid clientId, Guid id, IMediator mediator) =>
            Results.Ok(await mediator.Send(new GetContactQuery(id))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPost("", async (Guid clientId, CreateContactBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new CreateContactCommand(
                clientId, body.Code, body.Name, body.FiscalIdentifier, body.DocumentNumber, body.FiscalCondition,
                body.IsCustomer, body.IsSupplier, body.Address, body.City, body.Province, body.PostalCode,
                body.Phone, body.MobilePhone, body.Email, body.Website, body.Notes, body.Customer, body.Supplier))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPut("{id:guid}", async (Guid clientId, Guid id, UpdateContactBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdateContactCommand(
                id, body.Name, body.FiscalIdentifier, body.DocumentNumber, body.FiscalCondition,
                body.IsCustomer, body.IsSupplier, body.Address, body.City, body.Province, body.PostalCode,
                body.Phone, body.MobilePhone, body.Email, body.Website, body.Notes, body.IsActive, body.Customer, body.Supplier))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapDelete("{id:guid}", async (Guid clientId, Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteContactCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        return endpoints;
    }
}

internal sealed record CreateContactBody(
    string Code,
    string Name,
    string? FiscalIdentifier,
    string? DocumentNumber,
    FiscalCondition FiscalCondition,
    bool IsCustomer,
    bool IsSupplier,
    string? Address,
    string? City,
    string? Province,
    string? PostalCode,
    string? Phone,
    string? MobilePhone,
    string? Email,
    string? Website,
    string? Notes,
    CustomerSectionDto? Customer,
    SupplierSectionDto? Supplier);

internal sealed record UpdateContactBody(
    string Name,
    string? FiscalIdentifier,
    string? DocumentNumber,
    FiscalCondition FiscalCondition,
    bool IsCustomer,
    bool IsSupplier,
    string? Address,
    string? City,
    string? Province,
    string? PostalCode,
    string? Phone,
    string? MobilePhone,
    string? Email,
    string? Website,
    string? Notes,
    bool IsActive,
    CustomerSectionDto? Customer,
    SupplierSectionDto? Supplier);
