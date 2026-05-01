using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Application.ClientPadrones;

internal sealed record BrandDto(Guid Id, Guid ClientId, string Code, string Name, bool IsActive);

internal sealed record ListBrandsQuery(Guid ClientId, bool IncludeInactive) : IRequest<IReadOnlyList<BrandDto>>;

internal sealed class ListBrandsHandler(CatalogDbContext db) : IRequestHandler<ListBrandsQuery, IReadOnlyList<BrandDto>>
{
    public async Task<IReadOnlyList<BrandDto>> Handle(ListBrandsQuery request, CancellationToken cancellationToken)
    {
        IQueryable<Brand> q = db.Brands.AsNoTracking().Where(x => x.ClientId == request.ClientId);
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        return await q.OrderBy(x => x.Name)
            .Select(x => new BrandDto(x.Id, x.ClientId, x.Code, x.Name, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record CreateBrandCommand(Guid ClientId, string Code, string Name) : IRequest<BrandDto>;

internal sealed class CreateBrandValidator : AbstractValidator<CreateBrandCommand>
{
    public CreateBrandValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class CreateBrandHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<CreateBrandCommand, BrandDto>
{
    public async Task<BrandDto> Handle(CreateBrandCommand request, CancellationToken cancellationToken)
    {
        bool exists = await db.Brands.AnyAsync(x => x.ClientId == request.ClientId && x.Code == request.Code, cancellationToken);
        if (exists)
        {
            throw CatalogErrors.CodeAlreadyExists("marca", request.Code);
        }
        Brand entity = new()
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            Code = request.Code,
            Name = request.Name,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.Brands.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new BrandDto(entity.Id, entity.ClientId, entity.Code, entity.Name, entity.IsActive);
    }
}

internal sealed record UpdateBrandCommand(Guid Id, string Name, bool IsActive) : IRequest<BrandDto>;

internal sealed class UpdateBrandValidator : AbstractValidator<UpdateBrandCommand>
{
    public UpdateBrandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class UpdateBrandHandler(CatalogDbContext db) : IRequestHandler<UpdateBrandCommand, BrandDto>
{
    public async Task<BrandDto> Handle(UpdateBrandCommand request, CancellationToken cancellationToken)
    {
        Brand? entity = await db.Brands.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("marca");
        entity.Name = request.Name;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new BrandDto(entity.Id, entity.ClientId, entity.Code, entity.Name, entity.IsActive);
    }
}

internal sealed record DeleteBrandCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeleteBrandHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<DeleteBrandCommand, Unit>
{
    public async Task<Unit> Handle(DeleteBrandCommand request, CancellationToken cancellationToken)
    {
        Brand? entity = await db.Brands.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("marca");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
