using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Application.GlobalPadrones;

internal sealed record TaxRateDto(Guid Id, string Code, string Name, decimal Percentage, bool IsActive);

internal sealed record ListTaxRatesQuery(bool IncludeInactive) : IRequest<IReadOnlyList<TaxRateDto>>;

internal sealed class ListTaxRatesHandler(CatalogDbContext db) : IRequestHandler<ListTaxRatesQuery, IReadOnlyList<TaxRateDto>>
{
    public async Task<IReadOnlyList<TaxRateDto>> Handle(ListTaxRatesQuery request, CancellationToken cancellationToken)
    {
        IQueryable<TaxRate> q = db.TaxRates.AsNoTracking();
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        return await q.OrderBy(x => x.Name)
            .Select(x => new TaxRateDto(x.Id, x.Code, x.Name, x.Percentage, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record CreateTaxRateCommand(string Code, string Name, decimal Percentage) : IRequest<TaxRateDto>;

internal sealed class CreateTaxRateValidator : AbstractValidator<CreateTaxRateCommand>
{
    public CreateTaxRateValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Percentage).InclusiveBetween(0m, 100m);
    }
}

internal sealed class CreateTaxRateHandler(CatalogDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<CreateTaxRateCommand, TaxRateDto>
{
    public async Task<TaxRateDto> Handle(CreateTaxRateCommand request, CancellationToken cancellationToken)
    {
        bool exists = await db.TaxRates.AnyAsync(x => x.Code == request.Code, cancellationToken);
        if (exists)
        {
            throw CatalogErrors.CodeAlreadyExists("tasa de impuesto", request.Code);
        }

        TaxRate entity = new()
        {
            Id = Guid.NewGuid(),
            Code = request.Code,
            Name = request.Name,
            Percentage = request.Percentage,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.TaxRates.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new TaxRateDto(entity.Id, entity.Code, entity.Name, entity.Percentage, entity.IsActive);
    }
}

internal sealed record UpdateTaxRateCommand(Guid Id, string Name, decimal Percentage, bool IsActive) : IRequest<TaxRateDto>;

internal sealed class UpdateTaxRateValidator : AbstractValidator<UpdateTaxRateCommand>
{
    public UpdateTaxRateValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Percentage).InclusiveBetween(0m, 100m);
    }
}

internal sealed class UpdateTaxRateHandler(CatalogDbContext db) : IRequestHandler<UpdateTaxRateCommand, TaxRateDto>
{
    public async Task<TaxRateDto> Handle(UpdateTaxRateCommand request, CancellationToken cancellationToken)
    {
        TaxRate? entity = await db.TaxRates.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("tasa de impuesto");
        entity.Name = request.Name;
        entity.Percentage = request.Percentage;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new TaxRateDto(entity.Id, entity.Code, entity.Name, entity.Percentage, entity.IsActive);
    }
}

internal sealed record DeleteTaxRateCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeleteTaxRateHandler(CatalogDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<DeleteTaxRateCommand, Unit>
{
    public async Task<Unit> Handle(DeleteTaxRateCommand request, CancellationToken cancellationToken)
    {
        TaxRate? entity = await db.TaxRates.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("tasa de impuesto");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
