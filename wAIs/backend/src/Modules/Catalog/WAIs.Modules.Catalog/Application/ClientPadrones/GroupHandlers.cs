using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Application.ClientPadrones;

internal sealed record GroupDto(Guid Id, Guid ClientId, Guid? ParentGroupId, string Code, string Name, bool IsActive);

internal sealed record ListGroupsQuery(Guid ClientId, bool IncludeInactive) : IRequest<IReadOnlyList<GroupDto>>;

internal sealed class ListGroupsHandler(CatalogDbContext db) : IRequestHandler<ListGroupsQuery, IReadOnlyList<GroupDto>>
{
    public async Task<IReadOnlyList<GroupDto>> Handle(ListGroupsQuery request, CancellationToken cancellationToken)
    {
        IQueryable<Group> q = db.Groups.AsNoTracking().Where(x => x.ClientId == request.ClientId);
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        return await q.OrderBy(x => x.Name)
            .Select(x => new GroupDto(x.Id, x.ClientId, x.ParentGroupId, x.Code, x.Name, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record CreateGroupCommand(Guid ClientId, Guid? ParentGroupId, string Code, string Name) : IRequest<GroupDto>;

internal sealed class CreateGroupValidator : AbstractValidator<CreateGroupCommand>
{
    public CreateGroupValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.Code).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class CreateGroupHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<CreateGroupCommand, GroupDto>
{
    public async Task<GroupDto> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
    {
        if (request.ParentGroupId is Guid parentId)
        {
            bool parentOk = await db.Groups.AnyAsync(x => x.Id == parentId && x.ClientId == request.ClientId, cancellationToken);
            if (!parentOk)
            {
                throw CatalogErrors.NotFound("grupo padre");
            }
        }
        bool exists = await db.Groups.AnyAsync(x => x.ClientId == request.ClientId && x.Code == request.Code, cancellationToken);
        if (exists)
        {
            throw CatalogErrors.CodeAlreadyExists("grupo", request.Code);
        }
        Group entity = new()
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            ParentGroupId = request.ParentGroupId,
            Code = request.Code,
            Name = request.Name,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.Groups.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new GroupDto(entity.Id, entity.ClientId, entity.ParentGroupId, entity.Code, entity.Name, entity.IsActive);
    }
}

internal sealed record UpdateGroupCommand(Guid Id, Guid? ParentGroupId, string Name, bool IsActive) : IRequest<GroupDto>;

internal sealed class UpdateGroupValidator : AbstractValidator<UpdateGroupCommand>
{
    public UpdateGroupValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class UpdateGroupHandler(CatalogDbContext db) : IRequestHandler<UpdateGroupCommand, GroupDto>
{
    public async Task<GroupDto> Handle(UpdateGroupCommand request, CancellationToken cancellationToken)
    {
        Group? entity = await db.Groups.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("grupo");

        if (request.ParentGroupId is Guid newParent)
        {
            if (newParent == entity.Id)
            {
                throw CatalogErrors.CycleDetected();
            }
            // Walk ancestors of the proposed new parent and ensure entity.Id is not among them.
            Guid? cursor = newParent;
            HashSet<Guid> seen = [];
            while (cursor is Guid c)
            {
                if (!seen.Add(c))
                {
                    throw CatalogErrors.CycleDetected();
                }
                if (c == entity.Id)
                {
                    throw CatalogErrors.CycleDetected();
                }
                cursor = await db.Groups.AsNoTracking()
                    .Where(g => g.Id == c)
                    .Select(g => g.ParentGroupId)
                    .FirstOrDefaultAsync(cancellationToken);
            }
        }

        entity.ParentGroupId = request.ParentGroupId;
        entity.Name = request.Name;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new GroupDto(entity.Id, entity.ClientId, entity.ParentGroupId, entity.Code, entity.Name, entity.IsActive);
    }
}

internal sealed record DeleteGroupCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeleteGroupHandler(CatalogDbContext db, ICurrentUserAccessor current) : IRequestHandler<DeleteGroupCommand, Unit>
{
    public async Task<Unit> Handle(DeleteGroupCommand request, CancellationToken cancellationToken)
    {
        Group? entity = await db.Groups.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("grupo");
        bool hasChildren = await db.Groups.AnyAsync(x => x.ParentGroupId == request.Id, cancellationToken);
        if (hasChildren)
        {
            throw CatalogErrors.Conflict("No se puede eliminar un grupo con subgrupos.");
        }
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
