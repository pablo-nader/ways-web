using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using WAIs.Modules.Contacts.Api;
using WAIs.Modules.Contacts.Application;
using WAIs.Modules.Contacts.Infrastructure.Persistence;
using WAIs.Shared.Abstractions.Modules;

namespace WAIs.Modules.Contacts;

/// <summary>Contacts module: customers and suppliers, padrones, persons, payment accounts, product-supplier links.</summary>
public sealed class ContactsModule : IModule
{
    /// <inheritdoc />
    public string Name => "contacts";

    /// <inheritdoc />
    public void Register(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<ContactsDbContext>(opts =>
            opts.UseNpgsql(configuration.GetConnectionString("Postgres")));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ContactsModule).Assembly));
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        services.AddValidatorsFromAssembly(typeof(ContactsModule).Assembly);
    }

    /// <inheritdoc />
    public void MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/api/contacts/health", () => Results.Ok(new { module = "contacts", status = "ok" }))
            .WithTags("Contacts");
        endpoints.MapContactsPadrones();
        endpoints.MapContacts();
        endpoints.MapContactPersons();
        endpoints.MapSupplierPaymentAccounts();
        endpoints.MapProductSuppliers();
    }
}

/// <summary>Service collection extensions for the Contacts module.</summary>
public static class ContactsModuleExtensions
{
    /// <summary>Registers the Contacts module and its dependencies.</summary>
    public static IServiceCollection AddContactsModule(this IServiceCollection services, IConfiguration configuration)
    {
        ContactsModule module = new();
        module.Register(services, configuration);
        services.AddSingleton<IModule>(module);
        return services;
    }
}
