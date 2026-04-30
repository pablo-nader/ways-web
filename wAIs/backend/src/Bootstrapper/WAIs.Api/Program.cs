using Serilog;
using WAIs.Modules.Catalog;
using WAIs.Modules.Identity;
using WAIs.Modules.Sales;
using WAIs.Shared.Abstractions.Modules;

var builder = WebApplication.CreateBuilder(args);

// Logging
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .WriteTo.Console());

// Framework services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Modules (modular monolith composition root)
builder.Services
    .AddIdentityModule(builder.Configuration)
    .AddCatalogModule(builder.Configuration)
    .AddSalesModule(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.MapGet("/health", () => Results.Ok(new { status = "ok" })).WithTags("Meta");

// Each module wires its own endpoints.
foreach (var module in app.Services.GetServices<IModule>())
{
    module.MapEndpoints(app);
}

app.Run();

// Exposed for WebApplicationFactory<T> in integration tests.
public partial class Program;
