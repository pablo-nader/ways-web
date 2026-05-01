using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Catalog.Domain;
using WAIs.Modules.Catalog.Infrastructure.Persistence;
using WAIs.Modules.Identity.Infrastructure.Auth;

namespace WAIs.Modules.Catalog.Application.GlobalPadrones;

internal sealed record PresentationDto(Guid Id, string Code, string Name, bool IsActive);

internal sealed record ListPresentationsQuery(bool IncludeInactive) : IRequest<IReadOnlyList<PresentationDto>>;

internal sealed class ListPresentationsHandler(CatalogDbContext db) : IRequestHandler<ListPresentationsQuery, IReadOnlyList<PresentationDto>>
{
    public async Task<IReadOnlyList<PresentationDto>> Handle(ListPresentationsQuery request, CancellationToken cancellationToken)
    {
        IQueryable<Presentation> q = db.Presentations.AsNoTracking();
        if (!request.IncludeInactive)
        {
            q = q.Where(x => x.IsActive);
        }
        return await q.OrderBy(x => x.Name)
            .Select(x => new PresentationDto(x.Id, x.Code, x.Name, x.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record CreatePresentationCommand(string Code, string Name) : IRequest<PresentationDto>;

internal sealed class CreatePresentationValidator : AbstractValidator<CreatePresentationCommand>
{
    public CreatePresentationValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(64);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class CreatePresentationHandler(CatalogDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<CreatePresentationCommand, PresentationDto>
{
    public async Task<PresentationDto> Handle(CreatePresentationCommand request, CancellationToken cancellationToken)
    {
        bool exists = await db.Presentations.AnyAsync(x => x.Code == request.Code, cancellationToken);
        if (exists)
        {
            throw CatalogErrors.CodeAlreadyExists("presentación", request.Code);
        }
        Presentation entity = new()
        {
            Id = Guid.NewGuid(),
            Code = request.Code,
            Name = request.Name,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedBy = current.UserId,
        };
        db.Presentations.Add(entity);
        await db.SaveChangesAsync(cancellationToken);
        return new PresentationDto(entity.Id, entity.Code, entity.Name, entity.IsActive);
    }
}

internal sealed record UpdatePresentationCommand(Guid Id, string Name, bool IsActive) : IRequest<PresentationDto>;

internal sealed class UpdatePresentationValidator : AbstractValidator<UpdatePresentationCommand>
{
    public UpdatePresentationValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class UpdatePresentationHandler(CatalogDbContext db) : IRequestHandler<UpdatePresentationCommand, PresentationDto>
{
    public async Task<PresentationDto> Handle(UpdatePresentationCommand request, CancellationToken cancellationToken)
    {
        Presentation? entity = await db.Presentations.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("presentación");
        entity.Name = request.Name;
        entity.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new PresentationDto(entity.Id, entity.Code, entity.Name, entity.IsActive);
    }
}

internal sealed record DeletePresentationCommand(Guid Id) : IRequest<Unit>;

internal sealed class DeletePresentationHandler(CatalogDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<DeletePresentationCommand, Unit>
{
    public async Task<Unit> Handle(DeletePresentationCommand request, CancellationToken cancellationToken)
    {
        Presentation? entity = await db.Presentations.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken)
            ?? throw CatalogErrors.NotFound("presentación");
        entity.DeletedAt = DateTime.UtcNow;
        entity.DeletedBy = current.UserId;
        entity.IsActive = false;
        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
