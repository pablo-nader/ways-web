using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Contacts.Domain;
using WAIs.Modules.Contacts.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Contacts.Application.Contacts;

internal sealed record ContactPersonDto(Guid Id, Guid ContactId, string Name, string? Role, string? Phone, string? Email, bool IsActive);

internal sealed record ListContactPersonsQuery(Guid ContactId, bool IncludeInactive) : IRequest<IReadOnlyList<ContactPersonDto>>;

internal sealed class ListContactPersonsHandler(ContactsDbContext db) : IRequestHandler<ListContactPersonsQuery, IReadOnlyList<ContactPersonDto>>
{
    public async Task<IReadOnlyList<ContactPersonDto>> Handle(ListContactPersonsQuery request, CancellationToken cancellationToken)
    {
        IQueryable<ContactPerson> q = db.ContactPersons.AsNoTracking().Where(x => x.ContactId == request.ContactId);
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        return await q.OrderBy(x => x.Name)
            .Select(x => new ContactPersonDto(x.Id, x.ContactId, x.Name, x.Role, x.Phone, x.Email, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record CreateContactPersonCommand(Guid ContactId, string Name, string? Role, string? Phone, string? Email) : IRequest<ContactPersonDto>;

internal sealed class CreateContactPersonValidator : AbstractValidator<CreateContactPersonCommand>
{
    public CreateContactPersonValidator()
    {
        RuleFor(x => x.ContactId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}

internal sealed class CreateContactPersonHandler(ContactsDbContext db, ICurrentUserAccessor current) : IRequestHandler<CreateContactPersonCommand, ContactPersonDto>
{
    public async Task<ContactPersonDto> Handle(CreateContactPersonCommand request, CancellationToken cancellationToken)
    {
        bool contactExists = await db.Contacts.AnyAsync(x => x.Id == request.ContactId, cancellationToken);
        if (!contactExists)
        {
            throw ContactsErrors.NotFound("contacto");
        }
        ContactPerson entity = new()
        {
            Id = Guid.NewGuid(),
            ContactId = request.ContactId,
            Name = request.Name,
            Role = request.Role,
            Phone = request.Phone,
            Email = request.Email,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.ContactPersons.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new ContactPersonDto(entity.Id, entity.ContactId, entity.Name, entity.Role, entity.Phone, entity.Email, entity.IsActive);
    }
}

internal sealed record UpdateContactPersonCommand(Guid Id, string Name, string? Role, string? Phone, string? Email, bool IsActive) : IRequest<ContactPersonDto>;

internal sealed class UpdateContactPersonValidator : AbstractValidator<UpdateContactPersonCommand>
{
    public UpdateContactPersonValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email));
    }
}

internal sealed class UpdateContactPersonHandler(ContactsDbContext db) : IRequestHandler<UpdateContactPersonCommand, ContactPersonDto>
{
    public async Task<ContactPersonDto> Handle(UpdateContactPersonCommand request, CancellationToken cancellationToken)
    {
        ContactPerson? entity = await db.ContactPersons.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("persona de contacto");
        entity.Name = request.Name;
        entity.Role = request.Role;
        entity.Phone = request.Phone;
        entity.Email = request.Email;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new ContactPersonDto(entity.Id, entity.ContactId, entity.Name, entity.Role, entity.Phone, entity.Email, entity.IsActive);
    }
}

internal sealed record DeleteContactPersonCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeleteContactPersonHandler(ContactsDbContext db, ICurrentUserAccessor current) : IRequestHandler<DeleteContactPersonCommand, Unit>
{
    public async Task<Unit> Handle(DeleteContactPersonCommand request, CancellationToken cancellationToken)
    {
        ContactPerson? entity = await db.ContactPersons.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("persona de contacto");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
