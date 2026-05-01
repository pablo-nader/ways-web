using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Contacts.Domain;
using WAIs.Modules.Contacts.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Contacts.Application.Contacts;

internal sealed record ContactSummaryDto(
    Guid Id,
    Guid ClientId,
    string Code,
    string Name,
    string? FiscalIdentifier,
    FiscalCondition FiscalCondition,
    bool IsCustomer,
    bool IsSupplier,
    string? Email,
    string? Phone,
    bool IsActive);

internal sealed record CustomerSectionDto(
    Guid? CustomerCategoryId,
    Guid? DefaultPriceListId,
    Guid? PaymentTermId,
    decimal? CreditLimit,
    string? InstagramUrl,
    string? FacebookUrl,
    string? WhatsAppNumber,
    string? TikTokUrl,
    string? OtherSocialMedia,
    string? InvoicingNotes);

internal sealed record SupplierSectionDto(
    ContactDaysOfWeek OrderPickupDays,
    ContactDaysOfWeek DeliveryDays,
    int? LeadTimeDays,
    decimal? MinimumOrderAmount,
    Guid? PaymentTermId,
    string? Notes);

internal sealed record ContactDetailDto(
    Guid Id,
    Guid ClientId,
    string Code,
    string Name,
    string? FiscalIdentifier,
    string? DocumentNumber,
    FiscalCondition FiscalCondition,
    bool IsCustomer,
    bool IsSupplier,
    string? Address,
    string? City,
    string? Province,
    string? PostalCode,
    string? Phone,
    string? MobilePhone,
    string? Email,
    string? Website,
    string? Notes,
    bool IsActive,
    CustomerSectionDto? Customer,
    SupplierSectionDto? Supplier);

// ====== List ======
internal sealed record ListContactsQuery(
    Guid ClientId,
    string? Search,
    bool? IsCustomer,
    bool? IsSupplier,
    bool IncludeInactive,
    int Page,
    int PageSize) : IRequest<PagedResult<ContactSummaryDto>>;

internal sealed class ListContactsHandler(ContactsDbContext db) : IRequestHandler<ListContactsQuery, PagedResult<ContactSummaryDto>>
{
    public async Task<PagedResult<ContactSummaryDto>> Handle(ListContactsQuery request, CancellationToken cancellationToken)
    {
        int page = request.Page <= 0 ? 1 : request.Page;
        int size = request.PageSize is <= 0 or > 200 ? 50 : request.PageSize;

        IQueryable<Contact> q = db.Contacts.AsNoTracking().Where(x => x.ClientId == request.ClientId);
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        if (request.IsCustomer is true)
        {
            q = q.Where(x => x.IsCustomer);
        }
        if (request.IsSupplier is true)
        {
            q = q.Where(x => x.IsSupplier);
        }
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            string s = request.Search.Trim().ToLower();
            q = q.Where(x =>
                x.Name.ToLower().Contains(s) ||
                x.Code.ToLower().Contains(s) ||
                (x.FiscalIdentifier != null && x.FiscalIdentifier.Contains(s)));
        }

        int total = await q.CountAsync(cancellationToken);
        List<ContactSummaryDto> items = await q
            .OrderBy(x => x.Name)
            .Skip((page - 1) * size).Take(size)
            .Select(x => new ContactSummaryDto(
                x.Id, x.ClientId, x.Code, x.Name, x.FiscalIdentifier, x.FiscalCondition,
                x.IsCustomer, x.IsSupplier, x.Email, x.Phone, x.IsActive))
            .ToListAsync(cancellationToken);
        return new PagedResult<ContactSummaryDto>(items, total, page, size);
    }
}

// ====== Get ======
internal sealed record GetContactQuery(Guid Id) : IRequest<ContactDetailDto>;

internal sealed class GetContactHandler(ContactsDbContext db) : IRequestHandler<GetContactQuery, ContactDetailDto>
{
    public async Task<ContactDetailDto> Handle(GetContactQuery request, CancellationToken cancellationToken)
    {
        Contact? entity = await db.Contacts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("contacto");
        CustomerExtension? cx = entity.IsCustomer
            ? await db.CustomerExtensions.AsNoTracking().FirstOrDefaultAsync(x => x.ContactId == entity.Id, cancellationToken)
            : null;
        SupplierExtension? sx = entity.IsSupplier
            ? await db.SupplierExtensions.AsNoTracking().FirstOrDefaultAsync(x => x.ContactId == entity.Id, cancellationToken)
            : null;
        return ToDetail(entity, cx, sx);
    }

    internal static ContactDetailDto ToDetail(Contact e, CustomerExtension? cx, SupplierExtension? sx) =>
        new(e.Id, e.ClientId, e.Code, e.Name, e.FiscalIdentifier, e.DocumentNumber, e.FiscalCondition,
            e.IsCustomer, e.IsSupplier, e.Address, e.City, e.Province, e.PostalCode,
            e.Phone, e.MobilePhone, e.Email, e.Website, e.Notes, e.IsActive,
            cx is null ? null : new CustomerSectionDto(cx.CustomerCategoryId, cx.DefaultPriceListId, cx.PaymentTermId,
                cx.CreditLimit, cx.InstagramUrl, cx.FacebookUrl, cx.WhatsAppNumber, cx.TikTokUrl, cx.OtherSocialMedia, cx.InvoicingNotes),
            sx is null ? null : new SupplierSectionDto(sx.OrderPickupDays, sx.DeliveryDays, sx.LeadTimeDays,
                sx.MinimumOrderAmount, sx.PaymentTermId, sx.Notes));
}

// ====== Create ======
internal sealed record CreateContactCommand(
    Guid ClientId,
    string Code,
    string Name,
    string? FiscalIdentifier,
    string? DocumentNumber,
    FiscalCondition FiscalCondition,
    bool IsCustomer,
    bool IsSupplier,
    string? Address,
    string? City,
    string? Province,
    string? PostalCode,
    string? Phone,
    string? MobilePhone,
    string? Email,
    string? Website,
    string? Notes,
    CustomerSectionDto? Customer,
    SupplierSectionDto? Supplier) : IRequest<ContactDetailDto>;

internal sealed class CreateContactValidator : AbstractValidator<CreateContactCommand>
{
    public CreateContactValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x).Must(x => x.IsCustomer || x.IsSupplier)
            .WithMessage("El contacto debe ser cliente, proveedor, o ambos.");
        RuleFor(x => x.FiscalIdentifier!).Must(v => FiscalIdentifier.IsValid(v))
            .When(x => !string.IsNullOrWhiteSpace(x.FiscalIdentifier))
            .WithMessage("El CUIT/CUIL no es válido (dígito verificador incorrecto).");
    }
}

internal sealed class CreateContactHandler(ContactsDbContext db, ICurrentUserAccessor current) : IRequestHandler<CreateContactCommand, ContactDetailDto>
{
    public async Task<ContactDetailDto> Handle(CreateContactCommand request, CancellationToken cancellationToken)
    {
        bool codeExists = await db.Contacts.AnyAsync(x => x.ClientId == request.ClientId && x.Code == request.Code, cancellationToken);
        if (codeExists)
        {
            throw ContactsErrors.CodeAlreadyExists("contacto", request.Code);
        }

        string? fiscal = FiscalIdentifier.Normalize(request.FiscalIdentifier);
        if (!string.IsNullOrWhiteSpace(request.FiscalIdentifier) && fiscal is null)
        {
            throw ContactsErrors.InvalidFiscalId(request.FiscalIdentifier);
        }
        if (fiscal is not null)
        {
            bool fiscalExists = await db.Contacts.AnyAsync(x => x.ClientId == request.ClientId && x.FiscalIdentifier == fiscal, cancellationToken);
            if (fiscalExists)
            {
                throw ContactsErrors.FiscalIdAlreadyInUse(fiscal);
            }
        }

        Contact entity = new()
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            Code = request.Code,
            Name = request.Name,
            FiscalIdentifier = fiscal,
            DocumentNumber = request.DocumentNumber,
            FiscalCondition = request.FiscalCondition,
            IsCustomer = request.IsCustomer,
            IsSupplier = request.IsSupplier,
            Address = request.Address,
            City = request.City,
            Province = request.Province,
            PostalCode = request.PostalCode,
            Phone = request.Phone,
            MobilePhone = request.MobilePhone,
            Email = request.Email,
            Website = request.Website,
            Notes = request.Notes,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.Contacts.Add(entity);

        CustomerExtension? cx = null;
        if (entity.IsCustomer)
        {
            CustomerSectionDto c = request.Customer ?? new CustomerSectionDto(null, null, null, null, null, null, null, null, null, null);
            cx = new CustomerExtension
            {
                ContactId = entity.Id,
                CustomerCategoryId = c.CustomerCategoryId,
                DefaultPriceListId = c.DefaultPriceListId,
                PaymentTermId = c.PaymentTermId,
                CreditLimit = c.CreditLimit,
                InstagramUrl = c.InstagramUrl,
                FacebookUrl = c.FacebookUrl,
                WhatsAppNumber = c.WhatsAppNumber,
                TikTokUrl = c.TikTokUrl,
                OtherSocialMedia = c.OtherSocialMedia,
                InvoicingNotes = c.InvoicingNotes,
            };
            db.CustomerExtensions.Add(cx);
        }

        SupplierExtension? sx = null;
        if (entity.IsSupplier)
        {
            SupplierSectionDto s = request.Supplier ?? new SupplierSectionDto(ContactDaysOfWeek.None, ContactDaysOfWeek.None, null, null, null, null);
            sx = new SupplierExtension
            {
                ContactId = entity.Id,
                OrderPickupDays = s.OrderPickupDays,
                DeliveryDays = s.DeliveryDays,
                LeadTimeDays = s.LeadTimeDays,
                MinimumOrderAmount = s.MinimumOrderAmount,
                PaymentTermId = s.PaymentTermId,
                Notes = s.Notes,
            };
            db.SupplierExtensions.Add(sx);
        }

        await db.SaveChangesAsync(cancellationToken);
        return GetContactHandler.ToDetail(entity, cx, sx);
    }
}

// ====== Update ======
internal sealed record UpdateContactCommand(
    Guid Id,
    string Name,
    string? FiscalIdentifier,
    string? DocumentNumber,
    FiscalCondition FiscalCondition,
    bool IsCustomer,
    bool IsSupplier,
    string? Address,
    string? City,
    string? Province,
    string? PostalCode,
    string? Phone,
    string? MobilePhone,
    string? Email,
    string? Website,
    string? Notes,
    bool IsActive,
    CustomerSectionDto? Customer,
    SupplierSectionDto? Supplier) : IRequest<ContactDetailDto>;

internal sealed class UpdateContactValidator : AbstractValidator<UpdateContactCommand>
{
    public UpdateContactValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(300);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
        RuleFor(x => x).Must(x => x.IsCustomer || x.IsSupplier)
            .WithMessage("El contacto debe ser cliente, proveedor, o ambos.");
        RuleFor(x => x.FiscalIdentifier!).Must(v => FiscalIdentifier.IsValid(v))
            .When(x => !string.IsNullOrWhiteSpace(x.FiscalIdentifier))
            .WithMessage("El CUIT/CUIL no es válido (dígito verificador incorrecto).");
    }
}

internal sealed class UpdateContactHandler(ContactsDbContext db) : IRequestHandler<UpdateContactCommand, ContactDetailDto>
{
    public async Task<ContactDetailDto> Handle(UpdateContactCommand request, CancellationToken cancellationToken)
    {
        Contact? entity = await db.Contacts.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("contacto");

        string? fiscal = FiscalIdentifier.Normalize(request.FiscalIdentifier);
        if (!string.IsNullOrWhiteSpace(request.FiscalIdentifier) && fiscal is null)
        {
            throw ContactsErrors.InvalidFiscalId(request.FiscalIdentifier);
        }
        if (fiscal is not null && fiscal != entity.FiscalIdentifier)
        {
            bool dup = await db.Contacts.AnyAsync(x => x.ClientId == entity.ClientId && x.Id != entity.Id && x.FiscalIdentifier == fiscal, cancellationToken);
            if (dup)
            {
                throw ContactsErrors.FiscalIdAlreadyInUse(fiscal);
            }
        }

        entity.Name = request.Name;
        entity.FiscalIdentifier = fiscal;
        entity.DocumentNumber = request.DocumentNumber;
        entity.FiscalCondition = request.FiscalCondition;
        entity.IsCustomer = request.IsCustomer;
        entity.IsSupplier = request.IsSupplier;
        entity.Address = request.Address;
        entity.City = request.City;
        entity.Province = request.Province;
        entity.PostalCode = request.PostalCode;
        entity.Phone = request.Phone;
        entity.MobilePhone = request.MobilePhone;
        entity.Email = request.Email;
        entity.Website = request.Website;
        entity.Notes = request.Notes;
        entity.IsActive = request.IsActive;

        // Sync extensions
        CustomerExtension? cx = await db.CustomerExtensions.FirstOrDefaultAsync(x => x.ContactId == entity.Id, cancellationToken);
        if (entity.IsCustomer)
        {
            CustomerSectionDto c = request.Customer ?? new CustomerSectionDto(null, null, null, null, null, null, null, null, null, null);
            if (cx is null)
            {
                cx = new CustomerExtension { ContactId = entity.Id };
                db.CustomerExtensions.Add(cx);
            }
            cx.CustomerCategoryId = c.CustomerCategoryId;
            cx.DefaultPriceListId = c.DefaultPriceListId;
            cx.PaymentTermId = c.PaymentTermId;
            cx.CreditLimit = c.CreditLimit;
            cx.InstagramUrl = c.InstagramUrl;
            cx.FacebookUrl = c.FacebookUrl;
            cx.WhatsAppNumber = c.WhatsAppNumber;
            cx.TikTokUrl = c.TikTokUrl;
            cx.OtherSocialMedia = c.OtherSocialMedia;
            cx.InvoicingNotes = c.InvoicingNotes;
        }
        else if (cx is not null)
        {
            db.CustomerExtensions.Remove(cx);
            cx = null;
        }

        SupplierExtension? sx = await db.SupplierExtensions.FirstOrDefaultAsync(x => x.ContactId == entity.Id, cancellationToken);
        if (entity.IsSupplier)
        {
            SupplierSectionDto s = request.Supplier ?? new SupplierSectionDto(ContactDaysOfWeek.None, ContactDaysOfWeek.None, null, null, null, null);
            if (sx is null)
            {
                sx = new SupplierExtension { ContactId = entity.Id };
                db.SupplierExtensions.Add(sx);
            }
            sx.OrderPickupDays = s.OrderPickupDays;
            sx.DeliveryDays = s.DeliveryDays;
            sx.LeadTimeDays = s.LeadTimeDays;
            sx.MinimumOrderAmount = s.MinimumOrderAmount;
            sx.PaymentTermId = s.PaymentTermId;
            sx.Notes = s.Notes;
        }
        else if (sx is not null)
        {
            db.SupplierExtensions.Remove(sx);
            sx = null;
        }

        await db.SaveChangesAsync(cancellationToken);
        return GetContactHandler.ToDetail(entity, cx, sx);
    }
}

// ====== Delete ======
internal sealed record DeleteContactCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeleteContactHandler(ContactsDbContext db, ICurrentUserAccessor current) : IRequestHandler<DeleteContactCommand, Unit>
{
    public async Task<Unit> Handle(DeleteContactCommand request, CancellationToken cancellationToken)
    {
        Contact? entity = await db.Contacts.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("contacto");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
