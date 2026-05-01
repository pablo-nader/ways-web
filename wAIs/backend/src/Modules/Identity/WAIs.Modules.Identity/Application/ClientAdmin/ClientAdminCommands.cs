using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.ClientAdmin;

internal sealed record GetMyClientUsersQuery(Guid ClientId) : IRequest<IReadOnlyList<ClientUserDto>>;

internal sealed class GetMyClientUsersHandler(IdentityDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<GetMyClientUsersQuery, IReadOnlyList<ClientUserDto>>
{
    public async Task<IReadOnlyList<ClientUserDto>> Handle(
        GetMyClientUsersQuery request, CancellationToken cancellationToken)
    {
        EnsureScope(current, request.ClientId);

        Guid[] companyIds = await db.Companies
            .Where(c => c.ClientId == request.ClientId)
            .Select(c => c.Id)
            .ToArrayAsync(cancellationToken);

        Guid[] branchIds = await db.Branches
            .Where(b => companyIds.Contains(b.CompanyId))
            .Select(b => b.Id)
            .ToArrayAsync(cancellationToken);

        Guid[] usersByClient = await db.UserClientRoles
            .Where(r => r.ClientId == request.ClientId && r.Role != Role.Developer && r.Role != Role.ClientAdmin)
            .Select(r => r.UserId)
            .ToArrayAsync(cancellationToken);

        Guid[] usersByCompany = await db.UserCompanyRoles
            .Where(r => companyIds.Contains(r.CompanyId))
            .Select(r => r.UserId)
            .ToArrayAsync(cancellationToken);

        Guid[] usersByBranch = await db.UserBranchRoles
            .Where(r => branchIds.Contains(r.BranchId))
            .Select(r => r.UserId)
            .ToArrayAsync(cancellationToken);

        Guid[] userIds = [.. usersByClient.Concat(usersByCompany).Concat(usersByBranch).Distinct()];

        List<User> users = await db.Users
            .Where(u => userIds.Contains(u.Id))
            .OrderBy(u => u.Email)
            .ToListAsync(cancellationToken);

        var branchAssignmentRows = await (
            from r in db.UserBranchRoles
            join b in db.Branches on r.BranchId equals b.Id
            join co in db.Companies on b.CompanyId equals co.Id
            where userIds.Contains(r.UserId) && co.ClientId == request.ClientId
            select new
            {
                r.UserId,
                BranchId = b.Id,
                BranchName = b.Name,
                CompanyId = co.Id,
                CompanyName = co.Name,
                r.Role,
            }).ToListAsync(cancellationToken);

        return [.. users.Select(u => new ClientUserDto(
            u.Id, u.Email, u.FullName, u.IsActive,
            [.. branchAssignmentRows.Where(a => a.UserId == u.Id)
                .Select(a => new UserBranchAssignmentDto(
                    a.BranchId, a.BranchName, a.CompanyId, a.CompanyName, a.Role.ToString()))]))];
    }

    internal static void EnsureScope(ICurrentUserAccessor current, Guid clientId)
    {
        if (current.IsDeveloper)
        {
            return;
        }

        if (current.AdminClientId != clientId)
        {
            throw IdentityErrors.Forbidden("No tenés permisos sobre ese cliente.");
        }
    }
}

internal sealed record CreateUserForClientCommand(
    Guid ClientId,
    string Email,
    string FullName,
    string Password,
    Guid BranchId,
    Role Role)
    : IRequest<UserSummaryDto>;

internal sealed class CreateUserForClientValidator : AbstractValidator<CreateUserForClientCommand>
{
    public CreateUserForClientValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(200);
        RuleFor(x => x.BranchId).NotEmpty();
        RuleFor(x => x.Role)
            .Must(r => r != Role.Developer && r != Role.ClientAdmin)
            .WithMessage("ClientAdmin no puede crear roles Developer ni ClientAdmin.");
    }
}

internal sealed class CreateUserForClientHandler(
    IdentityDbContext db,
    IPasswordHasher hasher,
    ICurrentUserAccessor current)
    : IRequestHandler<CreateUserForClientCommand, UserSummaryDto>
{
    public async Task<UserSummaryDto> Handle(
        CreateUserForClientCommand request, CancellationToken cancellationToken)
    {
        GetMyClientUsersHandler.EnsureScope(current, request.ClientId);

        bool branchOk = await db.Branches
            .Join(db.Companies, b => b.CompanyId, c => c.Id, (b, c) => new { b.Id, c.ClientId })
            .AnyAsync(x => x.Id == request.BranchId && x.ClientId == request.ClientId, cancellationToken);

        if (!branchOk)
        {
            throw IdentityErrors.Forbidden("La sucursal no pertenece al cliente administrado.");
        }

        string email = request.Email.Trim().ToLowerInvariant();
        if (await db.Users.AnyAsync(u => u.Email == email, cancellationToken))
        {
            throw IdentityErrors.EmailAlreadyExists();
        }

        User user = new()
        {
            Id = Guid.NewGuid(),
            Email = email,
            FullName = request.FullName.Trim(),
            PasswordHash = hasher.Hash(request.Password),
            IsActive = true,
            EmailVerified = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        db.Users.Add(user);

        db.UserBranchRoles.Add(new UserBranchRole
        {
            UserId = user.Id,
            BranchId = request.BranchId,
            Role = request.Role,
            GrantedAt = DateTime.UtcNow,
            GrantedByUserId = current.UserId,
        });

        await db.SaveChangesAsync(cancellationToken);
        return new UserSummaryDto(user.Id, user.Email, user.FullName, user.IsActive);
    }
}

internal sealed record AssignBranchRoleCommand(Guid ClientId, Guid UserId, Guid BranchId, Role Role)
    : IRequest<MediatR.Unit>;

internal sealed class AssignBranchRoleValidator : AbstractValidator<AssignBranchRoleCommand>
{
    public AssignBranchRoleValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.BranchId).NotEmpty();
        RuleFor(x => x.Role)
            .Must(r => r != Role.Developer && r != Role.ClientAdmin)
            .WithMessage("Roles Developer/ClientAdmin no pueden asignarse desde acá.");
    }
}

internal sealed class AssignBranchRoleHandler(IdentityDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<AssignBranchRoleCommand, MediatR.Unit>
{
    public async Task<MediatR.Unit> Handle(AssignBranchRoleCommand request, CancellationToken cancellationToken)
    {
        GetMyClientUsersHandler.EnsureScope(current, request.ClientId);

        bool branchOk = await db.Branches
            .Join(db.Companies, b => b.CompanyId, c => c.Id, (b, c) => new { b.Id, c.ClientId })
            .AnyAsync(x => x.Id == request.BranchId && x.ClientId == request.ClientId, cancellationToken);
        if (!branchOk)
        {
            throw IdentityErrors.Forbidden("La sucursal no pertenece al cliente administrado.");
        }

        UserBranchRole? existing = await db.UserBranchRoles
            .FirstOrDefaultAsync(r => r.UserId == request.UserId && r.BranchId == request.BranchId, cancellationToken);

        if (existing is null)
        {
            db.UserBranchRoles.Add(new UserBranchRole
            {
                UserId = request.UserId,
                BranchId = request.BranchId,
                Role = request.Role,
                GrantedAt = DateTime.UtcNow,
                GrantedByUserId = current.UserId,
            });
        }
        else
        {
            existing.Role = request.Role;
            existing.GrantedAt = DateTime.UtcNow;
            existing.GrantedByUserId = current.UserId;
        }

        await db.SaveChangesAsync(cancellationToken);
        return MediatR.Unit.Value;
    }
}

internal sealed record RevokeBranchRoleCommand(Guid ClientId, Guid UserId, Guid BranchId) : IRequest<MediatR.Unit>;

internal sealed class RevokeBranchRoleHandler(IdentityDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<RevokeBranchRoleCommand, MediatR.Unit>
{
    public async Task<MediatR.Unit> Handle(RevokeBranchRoleCommand request, CancellationToken cancellationToken)
    {
        GetMyClientUsersHandler.EnsureScope(current, request.ClientId);

        bool branchOk = await db.Branches
            .Join(db.Companies, b => b.CompanyId, c => c.Id, (b, c) => new { b.Id, c.ClientId })
            .AnyAsync(x => x.Id == request.BranchId && x.ClientId == request.ClientId, cancellationToken);
        if (!branchOk)
        {
            throw IdentityErrors.Forbidden("La sucursal no pertenece al cliente administrado.");
        }

        UserBranchRole? existing = await db.UserBranchRoles
            .FirstOrDefaultAsync(r => r.UserId == request.UserId && r.BranchId == request.BranchId, cancellationToken);

        if (existing is not null)
        {
            db.UserBranchRoles.Remove(existing);
            await db.SaveChangesAsync(cancellationToken);
        }
        return MediatR.Unit.Value;
    }
}

internal sealed record SetClientUserActiveCommand(Guid ClientId, Guid UserId, bool IsActive) : IRequest<MediatR.Unit>;

internal sealed class SetClientUserActiveHandler(IdentityDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<SetClientUserActiveCommand, MediatR.Unit>
{
    public async Task<MediatR.Unit> Handle(SetClientUserActiveCommand request, CancellationToken cancellationToken)
    {
        GetMyClientUsersHandler.EnsureScope(current, request.ClientId);

        Guid[] companyIds = await db.Companies
            .Where(c => c.ClientId == request.ClientId)
            .Select(c => c.Id)
            .ToArrayAsync(cancellationToken);

        Guid[] branchIds = await db.Branches
            .Where(b => companyIds.Contains(b.CompanyId))
            .Select(b => b.Id)
            .ToArrayAsync(cancellationToken);

        bool isInScope = await db.UserBranchRoles.AnyAsync(
            r => r.UserId == request.UserId && branchIds.Contains(r.BranchId), cancellationToken)
            || await db.UserCompanyRoles.AnyAsync(
                r => r.UserId == request.UserId && companyIds.Contains(r.CompanyId), cancellationToken);

        if (!isInScope)
        {
            throw IdentityErrors.Forbidden("El usuario no pertenece a este cliente.");
        }

        User user = await db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken)
            ?? throw IdentityErrors.NotFound("Usuario");

        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);
        return MediatR.Unit.Value;
    }
}
