using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Application.ClientPadrones;

internal sealed record BusinessUnitDto(Guid Id, Guid ClientId, string Code, string Name, bool IsActive);

internal sealed record ListBusinessUnitsQuery(Guid ClientId, bool IncludeInactive) : IRequest<IReadOnlyList<BusinessUnitDto>>;

internal sealed class ListBusinessUnitsHandler(CatalogDbContext db) : IRequestHandler<ListBusinessUnitsQuery, IReadOnlyList<BusinessUnitDto>>
{
    public async Task<IReadOnlyList<BusinessUnitDto>> Handle(ListBusinessUnitsQuery request, CancellationToken cancellationToken)
    {
        IQueryable<BusinessUnit> q = db.BusinessUnits.AsNoTracking().Where(x => x.ClientId == request.ClientId);
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        return await q.OrderBy(x => x.Name)
            .Select(x => new BusinessUnitDto(x.Id, x.ClientId, x.Code, x.Name, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record CreateBusinessUnitCommand(Guid ClientId, string Code, string Name) : IRequest<BusinessUnitDto>;

internal sealed class CreateBusinessUnitValidator : AbstractValidator<CreateBusinessUnitCommand>
{
    public CreateBusinessUnitValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class CreateBusinessUnitHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<CreateBusinessUnitCommand, BusinessUnitDto>
{
    public async Task<BusinessUnitDto> Handle(CreateBusinessUnitCommand request, CancellationToken cancellationToken)
    {
        bool exists = await db.BusinessUnits.AnyAsync(x => x.ClientId == request.ClientId && x.Code == request.Code, cancellationToken);
        if (exists)
        {
            throw CatalogErrors.CodeAlreadyExists("unidad de negocio", request.Code);
        }
        BusinessUnit entity = new()
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            Code = request.Code,
            Name = request.Name,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.BusinessUnits.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new BusinessUnitDto(entity.Id, entity.ClientId, entity.Code, entity.Name, entity.IsActive);
    }
}

internal sealed record UpdateBusinessUnitCommand(Guid Id, string Name, bool IsActive) : IRequest<BusinessUnitDto>;

internal sealed class UpdateBusinessUnitValidator : AbstractValidator<UpdateBusinessUnitCommand>
{
    public UpdateBusinessUnitValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class UpdateBusinessUnitHandler(CatalogDbContext db) : IRequestHandler<UpdateBusinessUnitCommand, BusinessUnitDto>
{
    public async Task<BusinessUnitDto> Handle(UpdateBusinessUnitCommand request, CancellationToken cancellationToken)
    {
        BusinessUnit? entity = await db.BusinessUnits.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("unidad de negocio");
        entity.Name = request.Name;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new BusinessUnitDto(entity.Id, entity.ClientId, entity.Code, entity.Name, entity.IsActive);
    }
}

internal sealed record DeleteBusinessUnitCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeleteBusinessUnitHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<DeleteBusinessUnitCommand, Unit>
{
    public async Task<Unit> Handle(DeleteBusinessUnitCommand request, CancellationToken cancellationToken)
    {
        BusinessUnit? entity = await db.BusinessUnits.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("unidad de negocio");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
