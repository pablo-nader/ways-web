using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Catalog.Application.Stocks;

internal sealed record StockRowDto(Guid ProductId, string ProductCode, string ProductName, Guid BranchId, decimal Quantity, decimal MinimumStock, bool BelowMinimum);

internal sealed record ListStockQuery(Guid ClientId, Guid? BranchId, bool OnlyBelowMinimum, int Page, int PageSize) : IRequest<PagedResult<StockRowDto>>;

internal sealed class ListStockHandler(CatalogDbContext db) : IRequestHandler<ListStockQuery, PagedResult<StockRowDto>>
{
    public async Task<PagedResult<StockRowDto>> Handle(ListStockQuery request, CancellationToken cancellationToken)
    {
        int page = request.Page <= 0 ? 1 : request.Page;
        int pageSize = request.PageSize is <= 0 or > 200 ? 50 : request.PageSize;

        IQueryable<StockRowDto> q = from s in db.Stocks.AsNoTracking()
                                    join p in db.Products.AsNoTracking() on s.ProductId equals p.Id
                                    where p.ClientId == request.ClientId
                                    select new StockRowDto(p.Id, p.Code, p.Name, s.BranchId, s.Quantity, p.MinimumStock, s.Quantity < p.MinimumStock);
        if (request.BranchId is Guid bid)
        {
            q = q.Where(x => x.BranchId == bid);
        }
        if (request.OnlyBelowMinimum)
        {
            q = q.Where(x => x.BelowMinimum);
        }
        int total = await q.CountAsync(cancellationToken);
        List<StockRowDto> items = await q.OrderBy(x => x.ProductName).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return new PagedResult<StockRowDto>(items, total, page, pageSize);
    }
}

internal sealed record AdjustStockCommand(
    Guid ProductId,
    Guid BranchId,
    decimal Quantity,
    MovementType MovementType,
    string? Notes) : IRequest<StockRowDto>;

internal sealed class AdjustStockValidator : AbstractValidator<AdjustStockCommand>
{
    public AdjustStockValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.BranchId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0m);
        RuleFor(x => x.MovementType).Must(m =>
            m is MovementType.InitialEntry or MovementType.ManualIn or MovementType.ManualOut)
            .WithMessage("El tipo de movimiento debe ser un ajuste manual o ingreso inicial.");
        RuleFor(x => x.Notes).MaximumLength(1000);
    }
}

internal sealed class AdjustStockHandler(
    CatalogDbContext db,
    IdentityDbContext identity,
    ICurrentUserAccessor current) : IRequestHandler<AdjustStockCommand, StockRowDto>
{
    public async Task<StockRowDto> Handle(AdjustStockCommand request, CancellationToken cancellationToken)
    {
        Product product = await db.Products.FirstOrDefaultAsync(p => p.Id == request.ProductId, cancellationToken)
            ?? throw CatalogErrors.NotFound("producto");
        if (!product.TracksStock)
        {
            throw CatalogErrors.Conflict("El producto no maneja stock.");
        }

        bool allowNegative = await identity.Branches.AsNoTracking()
            .Where(b => b.Id == request.BranchId)
            .Select(b => (bool?)b.AllowNegativeStock)
            .FirstOrDefaultAsync(cancellationToken)
            ?? throw CatalogErrors.NotFound("sucursal");

        Stock? row = await db.Stocks.FirstOrDefaultAsync(
            s => s.ProductId == request.ProductId && s.BranchId == request.BranchId, cancellationToken);
        decimal before = row?.Quantity ?? 0m;
        decimal delta = request.MovementType == MovementType.ManualOut ? -request.Quantity : request.Quantity;
        decimal after = before + delta;
        if (after < 0m && !allowNegative)
        {
            throw CatalogErrors.NegativeStockNotAllowed();
        }

        DateTime now = DateTime.UtcNow;
        if (row is null)
        {
            row = new Stock
            {
                ProductId = request.ProductId,
                BranchId = request.BranchId,
                Quantity = after,
                LastUpdatedAt = now,
            };
            db.Stocks.Add(row);
        }
        else
        {
            row.Quantity = after;
            row.LastUpdatedAt = now;
        }

        db.StockMovements.Add(new StockMovement
        {
            Id = Guid.NewGuid(),
            ProductId = request.ProductId,
            BranchId = request.BranchId,
            MovementType = request.MovementType,
            Quantity = request.Quantity,
            QuantityBefore = before,
            QuantityAfter = after,
            Notes = request.Notes,
            CreatedAt = now,
            CreatedBy = current.UserId,
        });

        await db.SaveChangesAsync(cancellationToken);

        return new StockRowDto(product.Id, product.Code, product.Name, request.BranchId, after, product.MinimumStock, after < product.MinimumStock);
    }
}

internal sealed record StockMovementDto(
    Guid Id,
    Guid ProductId,
    Guid BranchId,
    MovementType MovementType,
    decimal Quantity,
    decimal QuantityBefore,
    decimal QuantityAfter,
    string? Notes,
    DateTime CreatedAt);

internal sealed record ListStockMovementsQuery(Guid ProductId, Guid? BranchId, int Page, int PageSize) : IRequest<PagedResult<StockMovementDto>>;

internal sealed class ListStockMovementsHandler(CatalogDbContext db) : IRequestHandler<ListStockMovementsQuery, PagedResult<StockMovementDto>>
{
    public async Task<PagedResult<StockMovementDto>> Handle(ListStockMovementsQuery request, CancellationToken cancellationToken)
    {
        int page = request.Page <= 0 ? 1 : request.Page;
        int pageSize = request.PageSize is <= 0 or > 200 ? 50 : request.PageSize;

        IQueryable<StockMovement> q = db.StockMovements.AsNoTracking().Where(x => x.ProductId == request.ProductId);
        if (request.BranchId is Guid bid)
        {
            q = q.Where(x => x.BranchId == bid);
        }
        int total = await q.CountAsync(cancellationToken);
        List<StockMovementDto> items = await q.OrderByDescending(x => x.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(x => new StockMovementDto(x.Id, x.ProductId, x.BranchId, x.MovementType, x.Quantity, x.QuantityBefore, x.QuantityAfter, x.Notes, x.CreatedAt))
            .ToListAsync(cancellationToken);
        return new PagedResult<StockMovementDto>(items, total, page, pageSize);
    }
}
