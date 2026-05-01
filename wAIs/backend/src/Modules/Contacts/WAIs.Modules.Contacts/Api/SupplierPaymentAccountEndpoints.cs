using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Contacts.Application.Contacts;
using WAIs.Modules.Contacts.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Contacts.Api;

internal static class SupplierPaymentAccountEndpoints
{
    public static IEndpointRouteBuilder MapSupplierPaymentAccounts(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder g = endpoints.MapGroup("/api/contacts/clients/{clientId:guid}/contacts/{contactId:guid}/payment-accounts").WithTags("Contacts/PaymentAccounts");

        g.MapGet("", async (Guid clientId, Guid contactId, IMediator mediator, bool includeInactive = false) =>
            Results.Ok(await mediator.Send(new ListSupplierPaymentAccountsQuery(contactId, includeInactive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPost("", async (Guid clientId, Guid contactId, CreateSupplierPaymentAccountBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new CreateSupplierPaymentAccountCommand(
                contactId, body.AccountType, body.AccountValue, body.BankName, body.HolderName, body.HolderFiscalId, body.IsDefault))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPut("{id:guid}", async (Guid clientId, Guid contactId, Guid id, UpdateSupplierPaymentAccountBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdateSupplierPaymentAccountCommand(
                id, body.AccountType, body.AccountValue, body.BankName, body.HolderName, body.HolderFiscalId, body.IsActive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPost("{id:guid}/default", async (Guid clientId, Guid contactId, Guid id, IMediator mediator) =>
            Results.Ok(await mediator.Send(new SetDefaultSupplierPaymentAccountCommand(id))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapDelete("{id:guid}", async (Guid clientId, Guid contactId, Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteSupplierPaymentAccountCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        return endpoints;
    }
}

internal sealed record CreateSupplierPaymentAccountBody(
    PaymentAccountType AccountType,
    string AccountValue,
    string? BankName,
    string? HolderName,
    string? HolderFiscalId,
    bool IsDefault);

internal sealed record UpdateSupplierPaymentAccountBody(
    PaymentAccountType AccountType,
    string AccountValue,
    string? BankName,
    string? HolderName,
    string? HolderFiscalId,
    bool IsActive);
