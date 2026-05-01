using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Contacts.Domain;
using WAIs.Modules.Contacts.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Contacts.Application.Padrones;

internal sealed record PaymentTermDto(Guid Id, Guid ClientId, string Code, string Name, int DaysNet, bool IsActive);

internal sealed record ListPaymentTermsQuery(Guid ClientId, bool IncludeInactive) : IRequest<IReadOnlyList<PaymentTermDto>>;

internal sealed class ListPaymentTermsHandler(ContactsDbContext db) : IRequestHandler<ListPaymentTermsQuery, IReadOnlyList<PaymentTermDto>>
{
    public async Task<IReadOnlyList<PaymentTermDto>> Handle(ListPaymentTermsQuery request, CancellationToken cancellationToken)
    {
        IQueryable<PaymentTerm> q = db.PaymentTerms.AsNoTracking().Where(x => x.ClientId == request.ClientId);
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        return await q.OrderBy(x => x.DaysNet).ThenBy(x => x.Name)
            .Select(x => new PaymentTermDto(x.Id, x.ClientId, x.Code, x.Name, x.DaysNet, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record CreatePaymentTermCommand(Guid ClientId, string Code, string Name, int DaysNet) : IRequest<PaymentTermDto>;

internal sealed class CreatePaymentTermValidator : AbstractValidator<CreatePaymentTermCommand>
{
    public CreatePaymentTermValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DaysNet).GreaterThanOrEqualTo(0);
    }
}

internal sealed class CreatePaymentTermHandler(ContactsDbContext db, ICurrentUserAccessor current) : IRequestHandler<CreatePaymentTermCommand, PaymentTermDto>
{
    public async Task<PaymentTermDto> Handle(CreatePaymentTermCommand request, CancellationToken cancellationToken)
    {
        bool exists = await db.PaymentTerms.AnyAsync(x => x.ClientId == request.ClientId && x.Code == request.Code, cancellationToken);
        if (exists)
        {
            throw ContactsErrors.CodeAlreadyExists("condición de pago", request.Code);
        }
        PaymentTerm entity = new()
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            Code = request.Code,
            Name = request.Name,
            DaysNet = request.DaysNet,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.PaymentTerms.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new PaymentTermDto(entity.Id, entity.ClientId, entity.Code, entity.Name, entity.DaysNet, entity.IsActive);
    }
}

internal sealed record UpdatePaymentTermCommand(Guid Id, string Name, int DaysNet, bool IsActive) : IRequest<PaymentTermDto>;

internal sealed class UpdatePaymentTermValidator : AbstractValidator<UpdatePaymentTermCommand>
{
    public UpdatePaymentTermValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DaysNet).GreaterThanOrEqualTo(0);
    }
}

internal sealed class UpdatePaymentTermHandler(ContactsDbContext db) : IRequestHandler<UpdatePaymentTermCommand, PaymentTermDto>
{
    public async Task<PaymentTermDto> Handle(UpdatePaymentTermCommand request, CancellationToken cancellationToken)
    {
        PaymentTerm? entity = await db.PaymentTerms.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("condición de pago");
        entity.Name = request.Name;
        entity.DaysNet = request.DaysNet;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new PaymentTermDto(entity.Id, entity.ClientId, entity.Code, entity.Name, entity.DaysNet, entity.IsActive);
    }
}

internal sealed record DeletePaymentTermCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeletePaymentTermHandler(ContactsDbContext db, ICurrentUserAccessor current) : IRequestHandler<DeletePaymentTermCommand, Unit>
{
    public async Task<Unit> Handle(DeletePaymentTermCommand request, CancellationToken cancellationToken)
    {
        PaymentTerm? entity = await db.PaymentTerms.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("condición de pago");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
