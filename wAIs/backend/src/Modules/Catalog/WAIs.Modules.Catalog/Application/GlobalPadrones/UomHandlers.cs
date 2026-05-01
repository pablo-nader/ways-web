using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Application.GlobalPadrones;

internal sealed record UnitOfMeasureDto(Guid Id, string Code, string Name, string Abbreviation, bool IsActive);

internal sealed record ListUomQuery(bool IncludeInactive) : IRequest<IReadOnlyList<UnitOfMeasureDto>>;

internal sealed class ListUomHandler(CatalogDbContext db) : IRequestHandler<ListUomQuery, IReadOnlyList<UnitOfMeasureDto>>
{
    public async Task<IReadOnlyList<UnitOfMeasureDto>> Handle(ListUomQuery request, CancellationToken cancellationToken)
    {
        IQueryable<UnitOfMeasure> q = db.UnitsOfMeasure.AsNoTracking();
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        return await q.OrderBy(x => x.Name)
            .Select(x => new UnitOfMeasureDto(x.Id, x.Code, x.Name, x.Abbreviation, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record CreateUomCommand(string Code, string Name, string Abbreviation) : IRequest<UnitOfMeasureDto>;

internal sealed class CreateUomValidator : AbstractValidator<CreateUomCommand>
{
    public CreateUomValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Abbreviation).NotEmpty().MaximumLength(16);
    }
}

internal sealed class CreateUomHandler(CatalogDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<CreateUomCommand, UnitOfMeasureDto>
{
    public async Task<UnitOfMeasureDto> Handle(CreateUomCommand request, CancellationToken cancellationToken)
    {
        bool exists = await db.UnitsOfMeasure.AnyAsync(x => x.Code == request.Code, cancellationToken);
        if (exists)
        {
            throw CatalogErrors.CodeAlreadyExists("unidad de medida", request.Code);
        }
        UnitOfMeasure entity = new()
        {
            Id = Guid.NewGuid(),
            Code = request.Code,
            Name = request.Name,
            Abbreviation = request.Abbreviation,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.UnitsOfMeasure.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new UnitOfMeasureDto(entity.Id, entity.Code, entity.Name, entity.Abbreviation, entity.IsActive);
    }
}

internal sealed record UpdateUomCommand(Guid Id, string Name, string Abbreviation, bool IsActive) : IRequest<UnitOfMeasureDto>;

internal sealed class UpdateUomValidator : AbstractValidator<UpdateUomCommand>
{
    public UpdateUomValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Abbreviation).NotEmpty().MaximumLength(16);
    }
}

internal sealed class UpdateUomHandler(CatalogDbContext db) : IRequestHandler<UpdateUomCommand, UnitOfMeasureDto>
{
    public async Task<UnitOfMeasureDto> Handle(UpdateUomCommand request, CancellationToken cancellationToken)
    {
        UnitOfMeasure? entity = await db.UnitsOfMeasure.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("unidad de medida");
        entity.Name = request.Name;
        entity.Abbreviation = request.Abbreviation;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new UnitOfMeasureDto(entity.Id, entity.Code, entity.Name, entity.Abbreviation, entity.IsActive);
    }
}

internal sealed record DeleteUomCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeleteUomHandler(CatalogDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<DeleteUomCommand, Unit>
{
    public async Task<Unit> Handle(DeleteUomCommand request, CancellationToken cancellationToken)
    {
        UnitOfMeasure? entity = await db.UnitsOfMeasure.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("unidad de medida");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
