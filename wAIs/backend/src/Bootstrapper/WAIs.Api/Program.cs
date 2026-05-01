using Serilog;
using WAIs.Modules.Catalog;
using WAIs.Modules.Contacts;
using WAIs.Modules.Identity;
using WAIs.Modules.Identity.Api;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Sales;
using WAIs.Shared.Abstractions.Modules;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .WriteTo.Console());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
    .AddIdentityModule(builder.Configuration)
    .AddCatalogModule(builder.Configuration)
    .AddContactsModule(builder.Configuration)
    .AddSalesModule(builder.Configuration);

var app = builder.Build();

app.UseIdentityExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok" })).WithTags("Meta");

app.MapGet("/api/dashboard", (ICurrentUserAccessor current) => Results.Ok(new
{
    message = $"Hola {current.Email ?? "anónimo"}, esta es tu primera ventana al WAIs POS.",
    userId = current.UserId,
    role = current.PrimaryRole?.ToString(),
    branchId = current.BranchId,
    adminClientId = current.AdminClientId,
}))
.WithTags("Demo")
.RequireAuthorization(IdentityPolicies.AnyAuthenticated);

foreach (IModule module in app.Services.GetServices<IModule>())
{
    module.MapEndpoints(app);
}

app.Run();

public partial class Program;
