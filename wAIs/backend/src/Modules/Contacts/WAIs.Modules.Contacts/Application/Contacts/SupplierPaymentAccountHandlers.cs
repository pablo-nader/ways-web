using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Contacts.Domain;
using WAIs.Modules.Contacts.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Contacts.Application.Contacts;

internal sealed record SupplierPaymentAccountDto(
    Guid Id,
    Guid ContactId,
    PaymentAccountType AccountType,
    string AccountValue,
    string? BankName,
    string? HolderName,
    string? HolderFiscalId,
    bool IsDefault,
    bool IsActive);

internal sealed record ListSupplierPaymentAccountsQuery(Guid ContactId, bool IncludeInactive) : IRequest<IReadOnlyList<SupplierPaymentAccountDto>>;

internal sealed class ListSupplierPaymentAccountsHandler(ContactsDbContext db) : IRequestHandler<ListSupplierPaymentAccountsQuery, IReadOnlyList<SupplierPaymentAccountDto>>
{
    public async Task<IReadOnlyList<SupplierPaymentAccountDto>> Handle(ListSupplierPaymentAccountsQuery request, CancellationToken cancellationToken)
    {
        IQueryable<SupplierPaymentAccount> q = db.SupplierPaymentAccounts.AsNoTracking().Where(x => x.ContactId == request.ContactId);
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        return await q.OrderByDescending(x => x.IsDefault).ThenBy(x => x.AccountType)
            .Select(x => new SupplierPaymentAccountDto(x.Id, x.ContactId, x.AccountType, x.AccountValue, x.BankName, x.HolderName, x.HolderFiscalId, x.IsDefault, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record CreateSupplierPaymentAccountCommand(
    Guid ContactId,
    PaymentAccountType AccountType,
    string AccountValue,
    string? BankName,
    string? HolderName,
    string? HolderFiscalId,
    bool IsDefault) : IRequest<SupplierPaymentAccountDto>;

internal sealed class CreateSupplierPaymentAccountValidator : AbstractValidator<CreateSupplierPaymentAccountCommand>
{
    public CreateSupplierPaymentAccountValidator()
    {
        RuleFor(x => x.ContactId).NotEmpty();
        RuleFor(x => x.AccountValue).NotEmpty().MaximumLength(120);
        RuleFor(x => x.HolderFiscalId!).Must(v => FiscalIdentifier.IsValid(v))
            .When(x => !string.IsNullOrWhiteSpace(x.HolderFiscalId))
            .WithMessage("El CUIT/CUIL del titular no es válido.");
    }
}

internal sealed class CreateSupplierPaymentAccountHandler(ContactsDbContext db, ICurrentUserAccessor current) : IRequestHandler<CreateSupplierPaymentAccountCommand, SupplierPaymentAccountDto>
{
    public async Task<SupplierPaymentAccountDto> Handle(CreateSupplierPaymentAccountCommand request, CancellationToken cancellationToken)
    {
        Contact? contact = await db.Contacts.FirstOrDefaultAsync(x => x.Id == request.ContactId, cancellationToken)
            ?? throw ContactsErrors.NotFound("contacto");
        if (!contact.IsSupplier)
        {
            throw ContactsErrors.InvalidContactType("Sólo los contactos marcados como proveedor pueden tener cuentas de pago.");
        }
        SupplierPaymentAccount entity = new()
        {
            Id = Guid.NewGuid(),
            ContactId = request.ContactId,
            AccountType = request.AccountType,
            AccountValue = request.AccountValue,
            BankName = request.BankName,
            HolderName = request.HolderName,
            HolderFiscalId = FiscalIdentifier.Normalize(request.HolderFiscalId) ?? request.HolderFiscalId,
            IsDefault = request.IsDefault,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        if (request.IsDefault)
        {
            await ClearDefaultAsync(db, request.ContactId, cancellationToken);
        }
        db.SupplierPaymentAccounts.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return Map(entity);
    }

    internal static async Task ClearDefaultAsync(ContactsDbContext db, Guid contactId, CancellationToken ct)
    {
        List<SupplierPaymentAccount> existing = await db.SupplierPaymentAccounts
            .Where(x => x.ContactId == contactId && x.IsDefault).ToListAsync(ct);
        foreach (SupplierPaymentAccount e in existing)
        {
            e.IsDefault = false;
        }
    }

    internal static SupplierPaymentAccountDto Map(SupplierPaymentAccount x) =>
        new(x.Id, x.ContactId, x.AccountType, x.AccountValue, x.BankName, x.HolderName, x.HolderFiscalId, x.IsDefault, x.IsActive);
}

internal sealed record UpdateSupplierPaymentAccountCommand(
    Guid Id,
    PaymentAccountType AccountType,
    string AccountValue,
    string? BankName,
    string? HolderName,
    string? HolderFiscalId,
    bool IsActive) : IRequest<SupplierPaymentAccountDto>;

internal sealed class UpdateSupplierPaymentAccountValidator : AbstractValidator<UpdateSupplierPaymentAccountCommand>
{
    public UpdateSupplierPaymentAccountValidator()
    {
        RuleFor(x => x.AccountValue).NotEmpty().MaximumLength(120);
    }
}

internal sealed class UpdateSupplierPaymentAccountHandler(ContactsDbContext db) : IRequestHandler<UpdateSupplierPaymentAccountCommand, SupplierPaymentAccountDto>
{
    public async Task<SupplierPaymentAccountDto> Handle(UpdateSupplierPaymentAccountCommand request, CancellationToken cancellationToken)
    {
        SupplierPaymentAccount? entity = await db.SupplierPaymentAccounts.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("cuenta de pago");
        entity.AccountType = request.AccountType;
        entity.AccountValue = request.AccountValue;
        entity.BankName = request.BankName;
        entity.HolderName = request.HolderName;
        entity.HolderFiscalId = FiscalIdentifier.Normalize(request.HolderFiscalId) ?? request.HolderFiscalId;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return CreateSupplierPaymentAccountHandler.Map(entity);
    }
}

internal sealed record SetDefaultSupplierPaymentAccountCommand(Guid Id) : IRequest<SupplierPaymentAccountDto>;

internal sealed class SetDefaultSupplierPaymentAccountHandler(ContactsDbContext db) : IRequestHandler<SetDefaultSupplierPaymentAccountCommand, SupplierPaymentAccountDto>
{
    public async Task<SupplierPaymentAccountDto> Handle(SetDefaultSupplierPaymentAccountCommand request, CancellationToken cancellationToken)
    {
        SupplierPaymentAccount? entity = await db.SupplierPaymentAccounts.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("cuenta de pago");
        await CreateSupplierPaymentAccountHandler.ClearDefaultAsync(db, entity.ContactId, cancellationToken);
        entity.IsDefault = true;
        await db.SaveChangesAsync(cancellationToken);
        return CreateSupplierPaymentAccountHandler.Map(entity);
    }
}

internal sealed record DeleteSupplierPaymentAccountCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeleteSupplierPaymentAccountHandler(ContactsDbContext db, ICurrentUserAccessor current) : IRequestHandler<DeleteSupplierPaymentAccountCommand, Unit>
{
    public async Task<Unit> Handle(DeleteSupplierPaymentAccountCommand request, CancellationToken cancellationToken)
    {
        SupplierPaymentAccount? entity = await db.SupplierPaymentAccounts.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("cuenta de pago");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        entity.IsDefault = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
