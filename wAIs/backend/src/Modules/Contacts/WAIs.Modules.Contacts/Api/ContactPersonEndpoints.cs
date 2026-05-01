using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using WAIs.Modules.Contacts.Application.Contacts;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Contacts.Api;

internal static class ContactPersonEndpoints
{
    public static IEndpointRouteBuilder MapContactPersons(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder g = endpoints.MapGroup("/api/contacts/clients/{clientId:guid}/contacts/{contactId:guid}/persons").WithTags("Contacts/Persons");

        g.MapGet("", async (Guid clientId, Guid contactId, IMediator mediator, bool includeInactive = false) =>
            Results.Ok(await mediator.Send(new ListContactPersonsQuery(contactId, includeInactive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPost("", async (Guid clientId, Guid contactId, CreateContactPersonBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new CreateContactPersonCommand(contactId, body.Name, body.Role, body.Phone, body.Email))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapPut("{id:guid}", async (Guid clientId, Guid contactId, Guid id, UpdateContactPersonBody body, IMediator mediator) =>
            Results.Ok(await mediator.Send(new UpdateContactPersonCommand(id, body.Name, body.Role, body.Phone, body.Email, body.IsActive))))
            .RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        g.MapDelete("{id:guid}", async (Guid clientId, Guid contactId, Guid id, IMediator mediator) =>
        {
            await mediator.Send(new DeleteContactPersonCommand(id));
            return Results.NoContent();
        }).RequireAuthorization(IdentityPolicies.ClientAdminOrDeveloper);

        return endpoints;
    }
}

internal sealed record CreateContactPersonBody(string Name, string? Role, string? Phone, string? Email);
internal sealed record UpdateContactPersonBody(string Name, string? Role, string? Phone, string? Email, bool IsActive);
