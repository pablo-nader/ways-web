using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Contacts.Domain;
using WAIs.Modules.Contacts.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Contacts.Application.Padrones;

internal sealed record CustomerCategoryDto(Guid Id, Guid ClientId, string Code, string Name, bool IsActive);

internal sealed record ListCustomerCategoriesQuery(Guid ClientId, bool IncludeInactive) : IRequest<IReadOnlyList<CustomerCategoryDto>>;

internal sealed class ListCustomerCategoriesHandler(ContactsDbContext db) : IRequestHandler<ListCustomerCategoriesQuery, IReadOnlyList<CustomerCategoryDto>>
{
    public async Task<IReadOnlyList<CustomerCategoryDto>> Handle(ListCustomerCategoriesQuery request, CancellationToken cancellationToken)
    {
        IQueryable<CustomerCategory> q = db.CustomerCategories.AsNoTracking().Where(x => x.ClientId == request.ClientId);
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        return await q.OrderBy(x => x.Name)
            .Select(x => new CustomerCategoryDto(x.Id, x.ClientId, x.Code, x.Name, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record CreateCustomerCategoryCommand(Guid ClientId, string Code, string Name) : IRequest<CustomerCategoryDto>;

internal sealed class CreateCustomerCategoryValidator : AbstractValidator<CreateCustomerCategoryCommand>
{
    public CreateCustomerCategoryValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class CreateCustomerCategoryHandler(ContactsDbContext db, ICurrentUserAccessor current) : IRequestHandler<CreateCustomerCategoryCommand, CustomerCategoryDto>
{
    public async Task<CustomerCategoryDto> Handle(CreateCustomerCategoryCommand request, CancellationToken cancellationToken)
    {
        bool exists = await db.CustomerCategories.AnyAsync(x => x.ClientId == request.ClientId && x.Code == request.Code, cancellationToken);
        if (exists)
        {
            throw ContactsErrors.CodeAlreadyExists("categoría de cliente", request.Code);
        }
        CustomerCategory entity = new()
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            Code = request.Code,
            Name = request.Name,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.CustomerCategories.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new CustomerCategoryDto(entity.Id, entity.ClientId, entity.Code, entity.Name, entity.IsActive);
    }
}

internal sealed record UpdateCustomerCategoryCommand(Guid Id, string Name, bool IsActive) : IRequest<CustomerCategoryDto>;

internal sealed class UpdateCustomerCategoryValidator : AbstractValidator<UpdateCustomerCategoryCommand>
{
    public UpdateCustomerCategoryValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class UpdateCustomerCategoryHandler(ContactsDbContext db) : IRequestHandler<UpdateCustomerCategoryCommand, CustomerCategoryDto>
{
    public async Task<CustomerCategoryDto> Handle(UpdateCustomerCategoryCommand request, CancellationToken cancellationToken)
    {
        CustomerCategory? entity = await db.CustomerCategories.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("categoría de cliente");
        entity.Name = request.Name;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new CustomerCategoryDto(entity.Id, entity.ClientId, entity.Code, entity.Name, entity.IsActive);
    }
}

internal sealed record DeleteCustomerCategoryCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeleteCustomerCategoryHandler(ContactsDbContext db, ICurrentUserAccessor current) : IRequestHandler<DeleteCustomerCategoryCommand, Unit>
{
    public async Task<Unit> Handle(DeleteCustomerCategoryCommand request, CancellationToken cancellationToken)
    {
        CustomerCategory? entity = await db.CustomerCategories.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw ContactsErrors.NotFound("categoría de cliente");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
