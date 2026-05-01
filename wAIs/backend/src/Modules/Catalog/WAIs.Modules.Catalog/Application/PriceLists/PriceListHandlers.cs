using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Application.PriceLists;

internal sealed record PriceListDto(
    Guid Id,
    Guid ClientId,
    string Code,
    string Name,
    bool IsDefault,
    decimal DefaultMarginPercent,
    decimal? RoundingAmount,
    bool IsActive);

internal sealed record ListPriceListsQuery(Guid ClientId, bool IncludeInactive) : IRequest<IReadOnlyList<PriceListDto>>;

internal sealed class ListPriceListsHandler(CatalogDbContext db) : IRequestHandler<ListPriceListsQuery, IReadOnlyList<PriceListDto>>
{
    public async Task<IReadOnlyList<PriceListDto>> Handle(ListPriceListsQuery request, CancellationToken cancellationToken)
    {
        IQueryable<PriceList> q = db.PriceLists.AsNoTracking().Where(x => x.ClientId == request.ClientId);
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        return await q.OrderByDescending(x => x.IsDefault).ThenBy(x => x.Name)
            .Select(x => new PriceListDto(x.Id, x.ClientId, x.Code, x.Name, x.IsDefault, x.DefaultMarginPercent, x.RoundingAmount, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record CreatePriceListCommand(
    Guid ClientId,
    string Code,
    string Name,
    bool IsDefault,
    decimal DefaultMarginPercent,
    decimal? RoundingAmount) : IRequest<PriceListDto>;

internal sealed class CreatePriceListValidator : AbstractValidator<CreatePriceListCommand>
{
    public CreatePriceListValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DefaultMarginPercent).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.RoundingAmount).GreaterThan(0m).When(x => x.RoundingAmount.HasValue);
    }
}

internal sealed class CreatePriceListHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<CreatePriceListCommand, PriceListDto>
{
    public async Task<PriceListDto> Handle(CreatePriceListCommand request, CancellationToken cancellationToken)
    {
        bool exists = await db.PriceLists.AnyAsync(x => x.ClientId == request.ClientId && x.Code == request.Code, cancellationToken);
        if (exists)
        {
            throw CatalogErrors.CodeAlreadyExists("lista de precios", request.Code);
        }
        if (request.IsDefault)
        {
            await ClearDefaultAsync(request.ClientId, cancellationToken);
        }
        PriceList entity = new()
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            Code = request.Code,
            Name = request.Name,
            IsDefault = request.IsDefault,
            DefaultMarginPercent = request.DefaultMarginPercent,
            RoundingAmount = request.RoundingAmount,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.PriceLists.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    private async Task ClearDefaultAsync(Guid clientId, CancellationToken ct)
    {
        List<PriceList> currents = await db.PriceLists.Where(x => x.ClientId == clientId && x.IsDefault).ToListAsync(ct);
        foreach (PriceList p in currents)
        {
            p.IsDefault = false;
        }
    }

    private static PriceListDto Map(PriceList x) =>
        new(x.Id, x.ClientId, x.Code, x.Name, x.IsDefault, x.DefaultMarginPercent, x.RoundingAmount, x.IsActive);
}

internal sealed record UpdatePriceListCommand(
    Guid Id,
    string Name,
    bool IsDefault,
    decimal DefaultMarginPercent,
    decimal? RoundingAmount,
    bool IsActive) : IRequest<PriceListDto>;

internal sealed class UpdatePriceListValidator : AbstractValidator<UpdatePriceListCommand>
{
    public UpdatePriceListValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DefaultMarginPercent).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.RoundingAmount).GreaterThan(0m).When(x => x.RoundingAmount.HasValue);
    }
}

internal sealed class UpdatePriceListHandler(CatalogDbContext db) : IRequestHandler<UpdatePriceListCommand, PriceListDto>
{
    public async Task<PriceListDto> Handle(UpdatePriceListCommand request, CancellationToken cancellationToken)
    {
        PriceList? entity = await db.PriceLists.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("lista de precios");
        if (request.IsDefault && !entity.IsDefault)
        {
            List<PriceList> others = await db.PriceLists
                .Where(x => x.ClientId == entity.ClientId && x.IsDefault && x.Id != entity.Id)
                .ToListAsync(cancellationToken);
            foreach (PriceList o in others)
            {
                o.IsDefault = false;
            }
        }
        entity.Name = request.Name;
        entity.IsDefault = request.IsDefault;
        entity.DefaultMarginPercent = request.DefaultMarginPercent;
        entity.RoundingAmount = request.RoundingAmount;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new PriceListDto(entity.Id, entity.ClientId, entity.Code, entity.Name, entity.IsDefault, entity.DefaultMarginPercent, entity.RoundingAmount, entity.IsActive);
    }
}

internal sealed record DeletePriceListCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeletePriceListHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<DeletePriceListCommand, Unit>
{
    public async Task<Unit> Handle(DeletePriceListCommand request, CancellationToken cancellationToken)
    {
        PriceList? entity = await db.PriceLists.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("lista de precios");
        if (entity.IsDefault)
        {
            throw CatalogErrors.Conflict("No se puede eliminar la lista de precios por defecto.");
        }
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

internal sealed record PriceListItemDto(
    Guid Id,
    Guid PriceListId,
    Guid ProductId,
    Guid? BranchId,
    decimal Price,
    decimal? PriceBeforeRounding,
    DateTime LastUpdatedAt);

internal sealed record SetPriceCommand(
    Guid PriceListId,
    Guid ProductId,
    Guid? BranchId,
    decimal Price) : IRequest<PriceListItemDto>;

internal sealed class SetPriceValidator : AbstractValidator<SetPriceCommand>
{
    public SetPriceValidator()
    {
        RuleFor(x => x.PriceListId).NotEmpty();
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0m);
    }
}

internal sealed class SetPriceHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<SetPriceCommand, PriceListItemDto>
{
    public async Task<PriceListItemDto> Handle(SetPriceCommand request, CancellationToken cancellationToken)
    {
        PriceList? list = await db.PriceLists.FirstOrDefaultAsync(x => x.Id == request.PriceListId, cancellationToken)
            ?? throw CatalogErrors.NotFound("lista de precios");
        bool productOk = await db.Products.AnyAsync(p => p.Id == request.ProductId && p.ClientId == list.ClientId, cancellationToken);
        if (!productOk)
        {
            throw CatalogErrors.NotFound("producto");
        }

        decimal rounded = PriceRounding.RoundUp(request.Price, list.RoundingAmount);
        DateTime now = DateTime.UtcNow;

        PriceListItem? item = await db.PriceListItems.FirstOrDefaultAsync(
            i => i.PriceListId == request.PriceListId && i.ProductId == request.ProductId && i.BranchId == request.BranchId,
            cancellationToken);

        decimal? oldPrice = item?.Price;

        if (item is null)
        {
            item = new PriceListItem
            {
                Id = Guid.NewGuid(),
                PriceListId = request.PriceListId,
                ProductId = request.ProductId,
                BranchId = request.BranchId,
                Price = rounded,
                PriceBeforeRounding = request.Price,
                LastUpdatedAt = now,
                LastUpdatedBy = current.UserId,
            };
            db.PriceListItems.Add(item);
        }
        else
        {
            item.Price = rounded;
            item.PriceBeforeRounding = request.Price;
            item.LastUpdatedAt = now;
            item.LastUpdatedBy = current.UserId;
        }

        db.PriceListItemHistory.Add(new PriceListItemHistory
        {
            Id = Guid.NewGuid(),
            PriceListId = request.PriceListId,
            ProductId = request.ProductId,
            BranchId = request.BranchId,
            PriceOld = oldPrice,
            PriceNew = rounded,
            ChangedAt = now,
            ChangedBy = current.UserId,
        });

        await db.SaveChangesAsync(cancellationToken);
        return new PriceListItemDto(item.Id, item.PriceListId, item.ProductId, item.BranchId, item.Price, item.PriceBeforeRounding, item.LastUpdatedAt);
    }
}

internal sealed record ListPriceItemsQuery(Guid PriceListId) : IRequest<IReadOnlyList<PriceListItemDto>>;

internal sealed class ListPriceItemsHandler(CatalogDbContext db) : IRequestHandler<ListPriceItemsQuery, IReadOnlyList<PriceListItemDto>>
{
    public async Task<IReadOnlyList<PriceListItemDto>> Handle(ListPriceItemsQuery request, CancellationToken cancellationToken)
    {
        return await db.PriceListItems.AsNoTracking()
            .Where(x => x.PriceListId == request.PriceListId)
            .OrderBy(x => x.ProductId)
            .Select(x => new PriceListItemDto(x.Id, x.PriceListId, x.ProductId, x.BranchId, x.Price, x.PriceBeforeRounding, x.LastUpdatedAt))
            .ToListAsync(cancellationToken);
    }
}
