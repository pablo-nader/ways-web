using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Contacts.Application.Padrones;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Contacts.Api;

internal static class ContactsPadroneEndpoints
{
    public static IEndpointRouteBuilder MapContactsPadrones(this IEndpointRouteBuilder endpoints)
    {
        // Payment terms
        RouteGroupBuilder pt = endpoints.MapGroup("/api/contacts/clients/{clientId:guid}/payment-terms").WithTags("Contacts/PaymentTerms");
        pt.MapGet("", async (Guid clientId, IMediator mediator, bool includeInactive = false) =>
            Results.Ok(await mediator.Send(new ListPaymentTermsQuery(clientId, includeInactive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        pt.MapPost("", async (Guid clientId, CreatePaymentTermBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new CreatePaymentTermCommand(clientId, body.Code, body.Name, body.DaysNet))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        pt.MapPut("{id:guid}", async (Guid clientId, Guid id, UpdatePaymentTermBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdatePaymentTermCommand(id, body.Name, body.DaysNet, body.IsActive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        pt.MapDelete("{id:guid}", async (Guid clientId, Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeletePaymentTermCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        // Customer categories
        RouteGroupBuilder cc = endpoints.MapGroup("/api/contacts/clients/{clientId:guid}/customer-categories").WithTags("Contacts/CustomerCategories");
        cc.MapGet("", async (Guid clientId, IMediator mediator, bool includeInactive = false) =>
            Results.Ok(await mediator.Send(new ListCustomerCategoriesQuery(clientId, includeInactive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        cc.MapPost("", async (Guid clientId, CreateCustomerCategoryBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new CreateCustomerCategoryCommand(clientId, body.Code, body.Name))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        cc.MapPut("{id:guid}", async (Guid clientId, Guid id, UpdateCustomerCategoryBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdateCustomerCategoryCommand(id, body.Name, body.IsActive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);
        cc.MapDelete("{id:guid}", async (Guid clientId, Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteCustomerCategoryCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        return endpoints;
    }
}

internal sealed record CreatePaymentTermBody(string Code, string Name, int DaysNet);
internal sealed record UpdatePaymentTermBody(string Name, int DaysNet, bool IsActive);
internal sealed record CreateCustomerCategoryBody(string Code, string Name);
internal sealed record UpdateCustomerCategoryBody(string Name, bool IsActive);
