using FluentValidation;
using MediatR;

namespace WAIs.Modules.Identity.Application;

internal sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (validators.Any())
        {
            ValidationContext<TRequest> context = new(request);
            FluentValidation.Results.ValidationResult[] results = await Task.WhenAll(
                validators.Select(v => v.ValidateAsync(context, cancellationToken)));
            FluentValidation.Results.ValidationFailure[] failures = [.. results
                .SelectMany(r => r.Errors)
                .Where(f => f is not null)];

            if (failures.Length > 0)
            {
                throw new ValidationException(failures);
            }
        }

        return await next();
    }
}
