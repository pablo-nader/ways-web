using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Contacts.Domain;
using WAIs.Modules.Contacts.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Contacts.Application.Products;

internal sealed record ProductSupplierDto(
    Guid ProductId,
    Guid SupplierId,
    Guid ClientId,
    string? SupplierProductCode,
    decimal? CostPrice,
    bool IsPreferred,
    int? LeadTimeDays,
    DateTime? LastPurchaseDate,
    string? Notes);

internal sealed record ProductSupplierWithSupplierDto(
    Guid ProductId,
    Guid SupplierId,
    string SupplierCode,
    string SupplierName,
    string? SupplierProductCode,
    decimal? CostPrice,
    bool IsPreferred,
    int? LeadTimeDays,
    DateTime? LastPurchaseDate,
    string? Notes);

internal sealed record ProductSupplierWithProductDto(
    Guid ProductId,
    Guid SupplierId,
    string ProductCode,
    string ProductName,
    string? SupplierProductCode,
    decimal? CostPrice,
    bool IsPreferred,
    int? LeadTimeDays,
    DateTime? LastPurchaseDate,
    string? Notes);

// ====== List by product ======
internal sealed record ListSuppliersForProductQuery(Guid ClientId, Guid ProductId) : IRequest<IReadOnlyList<ProductSupplierWithSupplierDto>>;

internal sealed class ListSuppliersForProductHandler(ContactsDbContext db) : IRequestHandler<ListSuppliersForProductQuery, IReadOnlyList<ProductSupplierWithSupplierDto>>
{
    public async Task<IReadOnlyList<ProductSupplierWithSupplierDto>> Handle(ListSuppliersForProductQuery request, CancellationToken cancellationToken) =>
        await (
            from ps in db.ProductSuppliers.AsNoTracking()
            join c in db.Contacts.AsNoTracking() on ps.SupplierId equals c.Id
            where ps.ClientId == request.ClientId && ps.ProductId == request.ProductId
            orderby ps.IsPreferred descending, c.Name
            select new ProductSupplierWithSupplierDto(
                ps.ProductId, ps.SupplierId, c.Code, c.Name,
                ps.SupplierProductCode, ps.CostPrice, ps.IsPreferred, ps.LeadTimeDays, ps.LastPurchaseDate, ps.Notes))
        .ToListAsync(cancellationToken);
}

// ====== List by supplier ======
internal sealed record ListProductsForSupplierQuery(Guid ClientId, Guid SupplierId) : IRequest<IReadOnlyList<ProductSupplierWithProductDto>>;

internal sealed class ListProductsForSupplierHandler(ContactsDbContext db, CatalogDbContext catalog) : IRequestHandler<ListProductsForSupplierQuery, IReadOnlyList<ProductSupplierWithProductDto>>
{
    public async Task<IReadOnlyList<ProductSupplierWithProductDto>> Handle(ListProductsForSupplierQuery request, CancellationToken cancellationToken)
    {
        List<ProductSupplier> links = await db.ProductSuppliers.AsNoTracking()
            .Where(x => x.ClientId == request.ClientId && x.SupplierId == request.SupplierId)
            .ToListAsync(cancellationToken);
        if (links.Count == 0)
        {
            return [];
        }
        Guid[] ids = [.. links.Select(x => x.ProductId)];
        Dictionary<Guid, (string Code, string Name)> products = await catalog.Products.AsNoTracking()
            .Where(p => ids.Contains(p.Id))
            .ToDictionaryAsync(p => p.Id, p => (p.Code, p.Name), cancellationToken);
        return [.. links
            .OrderByDescending(x => x.IsPreferred)
            .ThenBy(x => products.TryGetValue(x.ProductId, out (string Code, string Name) v) ? v.Name : string.Empty)
            .Select(x =>
            {
                (string Code, string Name) p = products.TryGetValue(x.ProductId, out (string Code, string Name) v) ? v : (string.Empty, string.Empty);
                return new ProductSupplierWithProductDto(
                    x.ProductId, x.SupplierId, p.Code, p.Name,
                    x.SupplierProductCode, x.CostPrice, x.IsPreferred, x.LeadTimeDays, x.LastPurchaseDate, x.Notes);
            })];
    }
}

// ====== Upsert ======
internal sealed record UpsertProductSupplierCommand(
    Guid ClientId,
    Guid ProductId,
    Guid SupplierId,
    string? SupplierProductCode,
    decimal? CostPrice,
    bool IsPreferred,
    int? LeadTimeDays,
    DateTime? LastPurchaseDate,
    string? Notes) : IRequest<ProductSupplierDto>;

internal sealed class UpsertProductSupplierValidator : AbstractValidator<UpsertProductSupplierCommand>
{
    public UpsertProductSupplierValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.SupplierId).NotEmpty();
        RuleFor(x => x.CostPrice).GreaterThanOrEqualTo(0).When(x => x.CostPrice.HasValue);
        RuleFor(x => x.LeadTimeDays).GreaterThanOrEqualTo(0).When(x => x.LeadTimeDays.HasValue);
    }
}

internal sealed class UpsertProductSupplierHandler(ContactsDbContext db, CatalogDbContext catalog, ICurrentUserAccessor current)
    : IRequestHandler<UpsertProductSupplierCommand, ProductSupplierDto>
{
    public async Task<ProductSupplierDto> Handle(UpsertProductSupplierCommand request, CancellationToken cancellationToken)
    {
        bool productOk = await catalog.Products.AnyAsync(p => p.Id == request.ProductId && p.ClientId == request.ClientId, cancellationToken);
        if (!productOk)
        {
            throw ContactsErrors.ProductNotFound();
        }
        Contact? supplier = await db.Contacts.FirstOrDefaultAsync(x => x.Id == request.SupplierId && x.ClientId == request.ClientId, cancellationToken)
            ?? throw ContactsErrors.NotFound("proveedor");
        if (!supplier.IsSupplier)
        {
            throw ContactsErrors.InvalidContactType("El contacto seleccionado no está marcado como proveedor.");
        }

        ProductSupplier? entity = await db.ProductSuppliers.FirstOrDefaultAsync(
            x => x.ProductId == request.ProductId && x.SupplierId == request.SupplierId, cancellationToken);
        bool isNew = entity is null;
        entity ??= new ProductSupplier
        {
            ProductId = request.ProductId,
            SupplierId = request.SupplierId,
            ClientId = request.ClientId,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        entity.SupplierProductCode = request.SupplierProductCode;
        entity.CostPrice = request.CostPrice;
        entity.IsPreferred = request.IsPreferred;
        entity.LeadTimeDays = request.LeadTimeDays;
        entity.LastPurchaseDate = request.LastPurchaseDate;
        entity.Notes = request.Notes;

        if (request.IsPreferred)
        {
            List<ProductSupplier> others = await db.ProductSuppliers
                .Where(x => x.ProductId == request.ProductId && x.SupplierId != request.SupplierId && x.IsPreferred)
                .ToListAsync(cancellationToken);
            foreach (ProductSupplier o in others)
            {
                o.IsPreferred = false;
            }
        }

        if (isNew)
        {
            db.ProductSuppliers.Add(entity);
        }
        await db.SaveChangesAsync(cancellationToken);
        return new ProductSupplierDto(entity.ProductId, entity.SupplierId, entity.ClientId,
            entity.SupplierProductCode, entity.CostPrice, entity.IsPreferred, entity.LeadTimeDays, entity.LastPurchaseDate, entity.Notes);
    }
}

// ====== Remove ======
internal sealed record RemoveProductSupplierCommand(Guid ProductId, Guid SupplierId) : IRequest<Unit>;

internal sealed class RemoveProductSupplierHandler(ContactsDbContext db) : IRequestHandler<RemoveProductSupplierCommand, Unit>
{
    public async Task<Unit> Handle(RemoveProductSupplierCommand request, CancellationToken cancellationToken)
    {
        ProductSupplier? entity = await db.ProductSuppliers.FirstOrDefaultAsync(
            x => x.ProductId == request.ProductId && x.SupplierId == request.SupplierId, cancellationToken)
            ?? throw ContactsErrors.NotFound("vínculo producto-proveedor");
        db.ProductSuppliers.Remove(entity);
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
