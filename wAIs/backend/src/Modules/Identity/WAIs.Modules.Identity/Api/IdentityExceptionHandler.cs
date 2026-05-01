using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WAIs.Modules.Identity.Application;
using WAIs.Shared.Abstractions.Errors;

namespace WAIs.Modules.Identity.Api;

/// <summary>Maps Identity-specific exceptions to HTTP responses.</summary>
public static class IdentityExceptionHandler
{
    /// <summary>Registers the global exception handler middleware.</summary>
    public static IApplicationBuilder UseIdentityExceptionHandler(this IApplicationBuilder app)
    {
        return app.UseExceptionHandler(builder => builder.Run(async ctx =>
        {
            IExceptionHandlerFeature? feature = ctx.Features.Get<IExceptionHandlerFeature>();
            Exception? error = feature?.Error;
            ILogger logger = ctx.RequestServices
                .GetRequiredService<ILoggerFactory>()
                .CreateLogger("IdentityExceptionHandler");

            switch (error)
            {
                case ICodedError coded:
                    logger.LogWarning(error, "Module error {Code}", coded.Code);
                    await Write(ctx, coded.HttpStatus, new { code = coded.Code, message = error!.Message });
                    break;

                case ValidationException ve:
                    logger.LogWarning(ve, "Validation failed");
                    await Write(ctx, StatusCodes.Status400BadRequest, new
                    {
                        code = "validation_error",
                        message = "Datos inválidos.",
                        errors = ve.Errors.Select(e => new { field = e.PropertyName, error = e.ErrorMessage }),
                    });
                    break;

                default:
                    logger.LogError(error, "Unhandled exception");
                    await Write(ctx, StatusCodes.Status500InternalServerError, new
                    {
                        code = "internal_error",
                        message = "Error interno.",
                    });
                    break;
            }
        }));
    }

    private static Task Write(HttpContext ctx, int status, object payload)
    {
        ctx.Response.StatusCode = status;
        ctx.Response.ContentType = "application/json";
        return ctx.Response.WriteAsJsonAsync(payload);
    }
}
