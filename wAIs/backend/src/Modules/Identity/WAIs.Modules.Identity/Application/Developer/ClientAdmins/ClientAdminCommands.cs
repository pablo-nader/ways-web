using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Developer.ClientAdmins;

internal sealed record AssignClientAdminCommand(Guid ClientId, Guid UserId) : IRequest<UserSummaryDto>;

internal sealed class AssignClientAdminValidator : AbstractValidator<AssignClientAdminCommand>
{
    public AssignClientAdminValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
    }
}

internal sealed class AssignClientAdminHandler(IdentityDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<AssignClientAdminCommand, UserSummaryDto>
{
    public async Task<UserSummaryDto> Handle(AssignClientAdminCommand request, CancellationToken cancellationToken)
    {
        Client client = await db.Clients.FirstOrDefaultAsync(c => c.Id == request.ClientId, cancellationToken)
            ?? throw IdentityErrors.NotFound("Cliente");

        User user = await db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken)
            ?? throw IdentityErrors.NotFound("Usuario");

        if (!user.IsActive)
        {
            throw IdentityErrors.Conflict("El usuario está inactivo.");
        }

        bool already = await db.UserClientRoles.AnyAsync(
            r => r.ClientId == client.Id && r.UserId == user.Id && r.Role == Role.ClientAdmin,
            cancellationToken);
        if (already)
        {
            throw IdentityErrors.Conflict("El usuario ya es ClientAdmin de ese cliente.");
        }

        db.UserClientRoles.Add(new UserClientRole
        {
            UserId = user.Id,
            ClientId = client.Id,
            Role = Role.ClientAdmin,
            GrantedAt = DateTime.UtcNow,
            GrantedByUserId = current.UserId,
        });
        await db.SaveChangesAsync(cancellationToken);

        return new UserSummaryDto(user.Id, user.Email, user.FullName, user.IsActive);
    }
}

internal sealed record RevokeClientAdminCommand(Guid ClientId, Guid UserId) : IRequest<MediatR.Unit>;

internal sealed class RevokeClientAdminHandler(IdentityDbContext db)
    : IRequestHandler<RevokeClientAdminCommand, MediatR.Unit>
{
    public async Task<MediatR.Unit> Handle(RevokeClientAdminCommand request, CancellationToken cancellationToken)
    {
        UserClientRole? assignment = await db.UserClientRoles.FirstOrDefaultAsync(
            r => r.ClientId == request.ClientId && r.UserId == request.UserId && r.Role == Role.ClientAdmin,
            cancellationToken);

        if (assignment is null)
        {
            throw IdentityErrors.NotFound("Asignación");
        }

        db.UserClientRoles.Remove(assignment);
        await db.SaveChangesAsync(cancellationToken);
        return MediatR.Unit.Value;
    }
}

internal sealed record GetClientAdminsQuery(Guid ClientId) : IRequest<IReadOnlyList<UserSummaryDto>>;

internal sealed class GetClientAdminsHandler(IdentityDbContext db)
    : IRequestHandler<GetClientAdminsQuery, IReadOnlyList<UserSummaryDto>>
{
    public async Task<IReadOnlyList<UserSummaryDto>> Handle(
        GetClientAdminsQuery request, CancellationToken cancellationToken)
    {
        Guid[] ids = await db.UserClientRoles
            .Where(r => r.ClientId == request.ClientId && r.Role == Role.ClientAdmin)
            .Select(r => r.UserId)
            .ToArrayAsync(cancellationToken);

        return await db.Users
            .Where(u => ids.Contains(u.Id))
            .OrderBy(u => u.Email)
            .Select(u => new UserSummaryDto(u.Id, u.Email, u.FullName, u.IsActive))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record SearchUsersQuery(string? Query) : IRequest<IReadOnlyList<UserSummaryDto>>;

internal sealed class SearchUsersHandler(IdentityDbContext db)
    : IRequestHandler<SearchUsersQuery, IReadOnlyList<UserSummaryDto>>
{
    public async Task<IReadOnlyList<UserSummaryDto>> Handle(
        SearchUsersQuery request, CancellationToken cancellationToken)
    {
        string q = (request.Query ?? string.Empty).Trim().ToLowerInvariant();
        IQueryable<User> users = db.Users;
        if (q.Length >= 2)
        {
            users = users.Where(u => u.Email.Contains(q) || u.FullName.ToLower().Contains(q));
        }

        return await users
            .OrderBy(u => u.Email)
            .Take(50)
            .Select(u => new UserSummaryDto(u.Id, u.Email, u.FullName, u.IsActive))
            .ToListAsync(cancellationToken);
    }
}
