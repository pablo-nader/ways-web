using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Catalog.Application.PriceLists;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Application.Products;

internal sealed record ProductSummaryDto(
    Guid Id,
    Guid ClientId,
    string Code,
    string Name,
    bool IsActive,
    bool TracksStock);

internal sealed record ProductDetailDto(
    Guid Id,
    Guid ClientId,
    string Code,
    string Name,
    string? Description,
    string? ImageUrl,
    Guid UnitOfMeasureId,
    Guid PresentationId,
    decimal QuantityPerPresentation,
    Guid BusinessUnitId,
    Guid TaxRateId,
    bool IsActive,
    bool TracksStock,
    bool IsWeightVariable,
    decimal MinimumStock,
    decimal MinimumOrderQuantity,
    IReadOnlyList<Guid> BrandIds,
    IReadOnlyList<Guid> GroupIds,
    IReadOnlyList<ProductBarcodeDto> Barcodes,
    IReadOnlyList<Guid> CompanyIds,
    IReadOnlyList<Guid> BranchIds);

internal sealed record ProductBarcodeDto(Guid Id, string Barcode, BarcodeType BarcodeType, bool IsPrimary);

internal sealed record CreateProductCommand(
    Guid ClientId,
    string Code,
    string Name,
    string? Description,
    string? ImageUrl,
    Guid UnitOfMeasureId,
    Guid PresentationId,
    decimal QuantityPerPresentation,
    Guid BusinessUnitId,
    Guid TaxRateId,
    bool TracksStock,
    bool IsWeightVariable,
    decimal MinimumStock,
    decimal MinimumOrderQuantity,
    IReadOnlyList<Guid> BrandIds,
    IReadOnlyList<Guid> GroupIds,
    IReadOnlyList<NewBarcode> Barcodes,
    decimal InitialPrice) : IRequest<ProductDetailDto>;

internal sealed record NewBarcode(string Barcode, BarcodeType BarcodeType, bool IsPrimary);

internal sealed class CreateProductValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Description).MaximumLength(2000);
        RuleFor(x => x.ImageUrl).MaximumLength(500);
        RuleFor(x => x.UnitOfMeasureId).NotEmpty();
        RuleFor(x => x.PresentationId).NotEmpty();
        RuleFor(x => x.QuantityPerPresentation).GreaterThan(0m);
        RuleFor(x => x.BusinessUnitId).NotEmpty();
        RuleFor(x => x.TaxRateId).NotEmpty();
        RuleFor(x => x.MinimumStock).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.MinimumOrderQuantity).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.InitialPrice).GreaterThanOrEqualTo(0m);
    }
}

internal sealed class CreateProductHandler(CatalogDbContext db, ICurrentUserAccessor current, IMediator mediator)
    : IRequestHandler<CreateProductCommand, ProductDetailDto>
{
    public async Task<ProductDetailDto> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (await db.Products.AnyAsync(p => p.ClientId == request.ClientId && p.Code == request.Code, cancellationToken))
        {
            throw CatalogErrors.CodeAlreadyExists("producto", request.Code);
        }

        // Validate referenced FKs (global padrones + per-client).
        if (!await db.UnitsOfMeasure.AnyAsync(x => x.Id == request.UnitOfMeasureId, cancellationToken))
        {
            throw CatalogErrors.NotFound("unidad de medida");
        }
        if (!await db.Presentations.AnyAsync(x => x.Id == request.PresentationId, cancellationToken))
        {
            throw CatalogErrors.NotFound("presentación");
        }
        if (!await db.TaxRates.AnyAsync(x => x.Id == request.TaxRateId, cancellationToken))
        {
            throw CatalogErrors.NotFound("tasa de impuesto");
        }
        if (!await db.BusinessUnits.AnyAsync(x => x.Id == request.BusinessUnitId && x.ClientId == request.ClientId, cancellationToken))
        {
            throw CatalogErrors.NotFound("unidad de negocio");
        }

        // Default price list is mandatory at create time.
        PriceList? defaultList = await db.PriceLists.FirstOrDefaultAsync(
            p => p.ClientId == request.ClientId && p.IsDefault && p.IsActive, cancellationToken)
            ?? throw CatalogErrors.MissingDefaultPriceList();

        // Validate barcodes uniqueness up front (active barcodes).
        if (request.Barcodes.Count > 0)
        {
            string[] codes = [.. request.Barcodes.Select(b => b.Barcode)];
            bool dup = await db.ProductBarcodes.AnyAsync(b => codes.Contains(b.Barcode), cancellationToken);
            if (dup)
            {
                throw CatalogErrors.BarcodeAlreadyAssigned(string.Join(", ", codes));
            }
        }

        DateTime now = DateTime.UtcNow;
        Product entity = new()
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            UnitOfMeasureId = request.UnitOfMeasureId,
            PresentationId = request.PresentationId,
            QuantityPerPresentation = request.QuantityPerPresentation,
            BusinessUnitId = request.BusinessUnitId,
            TaxRateId = request.TaxRateId,
            IsActive = true,
            TracksStock = request.TracksStock,
            IsWeightVariable = request.IsWeightVariable,
            MinimumStock = request.MinimumStock,
            MinimumOrderQuantity = request.MinimumOrderQuantity,
            CreatedAt = now,
            CreatedBy = current.UserId,
        };
        db.Products.Add(entity);

        foreach (Guid b in request.BrandIds.Distinct())
        {
            db.ProductBrands.Add(new ProductBrand { ProductId = entity.Id, BrandId = b });
        }
        foreach (Guid g in request.GroupIds.Distinct())
        {
            db.ProductGroups.Add(new ProductGroup { ProductId = entity.Id, GroupId = g });
        }
        foreach (NewBarcode bc in request.Barcodes)
        {
            db.ProductBarcodes.Add(new ProductBarcode
            {
                Id = Guid.NewGuid(),
                ProductId = entity.Id,
                Barcode = bc.Barcode,
                BarcodeType = bc.BarcodeType,
                IsPrimary = bc.IsPrimary,
                CreatedAt = now,
                CreatedBy = current.UserId,
            });
        }

        await db.SaveChangesAsync(cancellationToken);

        // Set initial price on the default price list (after the product exists).
        await mediator.Send(new SetPriceCommand(defaultList.Id, entity.Id, null, request.InitialPrice), cancellationToken);

        return await BuildDetailAsync(db, entity.Id, cancellationToken);
    }

    internal static async Task<ProductDetailDto> BuildDetailAsync(CatalogDbContext db, Guid id, CancellationToken ct)
    {
        Product entity = await db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct)
            ?? throw CatalogErrors.NotFound("producto");
        Guid[] brands = [.. await db.ProductBrands.Where(x => x.ProductId == id).Select(x => x.BrandId).ToListAsync(ct)];
        Guid[] groups = [.. await db.ProductGroups.Where(x => x.ProductId == id).Select(x => x.GroupId).ToListAsync(ct)];
        List<ProductBarcodeDto> codes = await db.ProductBarcodes
            .Where(x => x.ProductId == id)
            .Select(x => new ProductBarcodeDto(x.Id, x.Barcode, x.BarcodeType, x.IsPrimary))
            .ToListAsync(ct);
        Guid[] companies = [.. await db.ProductCompanyLinks.Where(x => x.ProductId == id).Select(x => x.CompanyId).ToListAsync(ct)];
        Guid[] branches = [.. await db.ProductBranchLinks.Where(x => x.ProductId == id).Select(x => x.BranchId).ToListAsync(ct)];
        return new ProductDetailDto(
            entity.Id, entity.ClientId, entity.Code, entity.Name, entity.Description, entity.ImageUrl,
            entity.UnitOfMeasureId, entity.PresentationId, entity.QuantityPerPresentation,
            entity.BusinessUnitId, entity.TaxRateId, entity.IsActive, entity.TracksStock, entity.IsWeightVariable,
            entity.MinimumStock, entity.MinimumOrderQuantity,
            brands, groups, codes, companies, branches);
    }
}

internal sealed record UpdateProductCommand(
    Guid Id,
    string Name,
    string? Description,
    string? ImageUrl,
    Guid UnitOfMeasureId,
    Guid PresentationId,
    decimal QuantityPerPresentation,
    Guid BusinessUnitId,
    Guid TaxRateId,
    bool IsActive,
    bool TracksStock,
    bool IsWeightVariable,
    decimal MinimumStock,
    decimal MinimumOrderQuantity,
    IReadOnlyList<Guid> BrandIds,
    IReadOnlyList<Guid> GroupIds) : IRequest<ProductDetailDto>;

internal sealed class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.QuantityPerPresentation).GreaterThan(0m);
        RuleFor(x => x.MinimumStock).GreaterThanOrEqualTo(0m);
        RuleFor(x => x.MinimumOrderQuantity).GreaterThanOrEqualTo(0m);
    }
}

internal sealed class UpdateProductHandler(CatalogDbContext db) : IRequestHandler<UpdateProductCommand, ProductDetailDto>
{
    public async Task<ProductDetailDto> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        Product entity = await db.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("producto");

        entity.Name = request.Name;
        entity.Description = request.Description;
        entity.ImageUrl = request.ImageUrl;
        entity.UnitOfMeasureId = request.UnitOfMeasureId;
        entity.PresentationId = request.PresentationId;
        entity.QuantityPerPresentation = request.QuantityPerPresentation;
        entity.BusinessUnitId = request.BusinessUnitId;
        entity.TaxRateId = request.TaxRateId;
        entity.IsActive = request.IsActive;
        entity.TracksStock = request.TracksStock;
        entity.IsWeightVariable = request.IsWeightVariable;
        entity.MinimumStock = request.MinimumStock;
        entity.MinimumOrderQuantity = request.MinimumOrderQuantity;

        // Replace brands/groups.
        List<ProductBrand> currentBrands = await db.ProductBrands.Where(x => x.ProductId == request.Id).ToListAsync(cancellationToken);
        db.ProductBrands.RemoveRange(currentBrands);
        foreach (Guid b in request.BrandIds.Distinct())
        {
            db.ProductBrands.Add(new ProductBrand { ProductId = request.Id, BrandId = b });
        }
        List<ProductGroup> currentGroups = await db.ProductGroups.Where(x => x.ProductId == request.Id).ToListAsync(cancellationToken);
        db.ProductGroups.RemoveRange(currentGroups);
        foreach (Guid g in request.GroupIds.Distinct())
        {
            db.ProductGroups.Add(new ProductGroup { ProductId = request.Id, GroupId = g });
        }

        await db.SaveChangesAsync(cancellationToken);
        return await CreateProductHandler.BuildDetailAsync(db, request.Id, cancellationToken);
    }
}

internal sealed record DeleteProductCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeleteProductHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<DeleteProductCommand, Unit>
{
    public async Task<Unit> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        Product entity = await db.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("producto");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

internal sealed record GetProductQuery(Guid Id) : IRequest<ProductDetailDto>;

internal sealed class GetProductHandler(CatalogDbContext db) : IRequestHandler<GetProductQuery, ProductDetailDto>
{
    public Task<ProductDetailDto> Handle(GetProductQuery request, CancellationToken cancellationToken)
        => CreateProductHandler.BuildDetailAsync(db, request.Id, cancellationToken);
}

internal sealed record ListProductsQuery(
    Guid ClientId,
    string? Search,
    Guid? BrandId,
    Guid? GroupId,
    Guid? BusinessUnitId,
    bool IncludeInactive,
    int Page,
    int PageSize) : IRequest<PagedResult<ProductSummaryDto>>;

internal sealed class ListProductsHandler(CatalogDbContext db) : IRequestHandler<ListProductsQuery, PagedResult<ProductSummaryDto>>
{
    public async Task<PagedResult<ProductSummaryDto>> Handle(ListProductsQuery request, CancellationToken cancellationToken)
    {
        int page = request.Page <= 0 ? 1 : request.Page;
        int pageSize = request.PageSize is <= 0 or > 200 ? 50 : request.PageSize;

        IQueryable<Product> q = db.Products.AsNoTracking().Where(p => p.ClientId == request.ClientId);
        if (!request.IncludeInactive)
        {
            q = q.Where(p => p.IsActive);
        }
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            string s = request.Search.Trim().ToLowerInvariant();
            q = q.Where(p => p.Name.ToLower().Contains(s) || p.Code.ToLower().Contains(s));
        }
        if (request.BusinessUnitId is Guid bu)
        {
            q = q.Where(p => p.BusinessUnitId == bu);
        }
        if (request.BrandId is Guid br)
        {
            q = q.Where(p => db.ProductBrands.Any(pb => pb.ProductId == p.Id && pb.BrandId == br));
        }
        if (request.GroupId is Guid gr)
        {
            q = q.Where(p => db.ProductGroups.Any(pg => pg.ProductId == p.Id && pg.GroupId == gr));
        }

        int total = await q.CountAsync(cancellationToken);
        List<ProductSummaryDto> items = await q
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ProductSummaryDto(p.Id, p.ClientId, p.Code, p.Name, p.IsActive, p.TracksStock))
            .ToListAsync(cancellationToken);
        return new PagedResult<ProductSummaryDto>(items, total, page, pageSize);
    }
}

internal sealed record GetProductByBarcodeQuery(string Barcode) : IRequest<ProductDetailDto>;

internal sealed class GetProductByBarcodeHandler(CatalogDbContext db) : IRequestHandler<GetProductByBarcodeQuery, ProductDetailDto>
{
    public async Task<ProductDetailDto> Handle(GetProductByBarcodeQuery request, CancellationToken cancellationToken)
    {
        Guid? productId = await db.ProductBarcodes.AsNoTracking()
            .Where(b => b.Barcode == request.Barcode)
            .Select(b => (Guid?)b.ProductId)
            .FirstOrDefaultAsync(cancellationToken);
        if (productId is null)
        {
            throw CatalogErrors.NotFound("producto");
        }
        return await CreateProductHandler.BuildDetailAsync(db, productId.Value, cancellationToken);
    }
}

internal sealed record AddBarcodeCommand(Guid ProductId, string Barcode, BarcodeType BarcodeType, bool IsPrimary) : IRequest<ProductBarcodeDto>;

internal sealed class AddBarcodeValidator : AbstractValidator<AddBarcodeCommand>
{
    public AddBarcodeValidator()
    {
        RuleFor(x => x.Barcode).NotEmpty().MaximumLength(64);
    }
}

internal sealed class AddBarcodeHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<AddBarcodeCommand, ProductBarcodeDto>
{
    public async Task<ProductBarcodeDto> Handle(AddBarcodeCommand request, CancellationToken cancellationToken)
    {
        bool productOk = await db.Products.AnyAsync(p => p.Id == request.ProductId, cancellationToken);
        if (!productOk)
        {
            throw CatalogErrors.NotFound("producto");
        }
        bool dup = await db.ProductBarcodes.AnyAsync(b => b.Barcode == request.Barcode, cancellationToken);
        if (dup)
        {
            throw CatalogErrors.BarcodeAlreadyAssigned(request.Barcode);
        }
        ProductBarcode entity = new()
        {
            Id = Guid.NewGuid(),
            ProductId = request.ProductId,
            Barcode = request.Barcode,
            BarcodeType = request.BarcodeType,
            IsPrimary = request.IsPrimary,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.ProductBarcodes.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new ProductBarcodeDto(entity.Id, entity.Barcode, entity.BarcodeType, entity.IsPrimary);
    }
}

internal sealed record RemoveBarcodeCommand(Guid BarcodeId) : IRequest<Unit>;

internal sealed class RemoveBarcodeHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<RemoveBarcodeCommand, Unit>
{
    public async Task<Unit> Handle(RemoveBarcodeCommand request, CancellationToken cancellationToken)
    {
        ProductBarcode? entity = await db.ProductBarcodes.FirstOrDefaultAsync(x => x.Id == request.BarcodeId, cancellationToken)
            ?? throw CatalogErrors.NotFound("código de barras");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}

internal sealed record SetAvailabilityCommand(
    Guid ProductId,
    IReadOnlyList<Guid> CompanyIds,
    IReadOnlyList<Guid> BranchIds) : IRequest<ProductDetailDto>;

internal sealed class SetAvailabilityHandler(CatalogDbContext db) : IRequestHandler<SetAvailabilityCommand, ProductDetailDto>
{
    public async Task<ProductDetailDto> Handle(SetAvailabilityCommand request, CancellationToken cancellationToken)
    {
        bool productOk = await db.Products.AnyAsync(p => p.Id == request.ProductId, cancellationToken);
        if (!productOk)
        {
            throw CatalogErrors.NotFound("producto");
        }
        List<ProductCompanyLink> currentC = await db.ProductCompanyLinks.Where(x => x.ProductId == request.ProductId).ToListAsync(cancellationToken);
        db.ProductCompanyLinks.RemoveRange(currentC);
        foreach (Guid c in request.CompanyIds.Distinct())
        {
            db.ProductCompanyLinks.Add(new ProductCompanyLink { ProductId = request.ProductId, CompanyId = c });
        }
        List<ProductBranchLink> currentB = await db.ProductBranchLinks.Where(x => x.ProductId == request.ProductId).ToListAsync(cancellationToken);
        db.ProductBranchLinks.RemoveRange(currentB);
        foreach (Guid b in request.BranchIds.Distinct())
        {
            db.ProductBranchLinks.Add(new ProductBranchLink { ProductId = request.ProductId, BranchId = b });
        }
        await db.SaveChangesAsync(cancellationToken);
        return await CreateProductHandler.BuildDetailAsync(db, request.ProductId, cancellationToken);
    }
}
