using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Developer.Clients;

internal sealed record CreateClientCommand(string Name) : IRequest<ClientDto>;

internal sealed class CreateClientValidator : AbstractValidator<CreateClientCommand>
{
    public CreateClientValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class CreateClientHandler(IdentityDbContext db, ICurrentUserAccessor current)
    : IRequestHandler<CreateClientCommand, ClientDto>
{
    public async Task<ClientDto> Handle(CreateClientCommand request, CancellationToken cancellationToken)
    {
        string name = request.Name.Trim();
        if (await db.Clients.AnyAsync(c => c.Name == name, cancellationToken))
        {
            throw IdentityErrors.Conflict("Ya existe un cliente con ese nombre.");
        }

        Client client = new()
        {
            Id = Guid.NewGuid(),
            Name = name,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = current.UserId,
        };
        db.Clients.Add(client);
        await db.SaveChangesAsync(cancellationToken);

        return new ClientDto(client.Id, client.Name, client.IsActive, client.CreatedAt);
    }
}

internal sealed record UpdateClientCommand(Guid Id, string Name) : IRequest<ClientDto>;

internal sealed class UpdateClientValidator : AbstractValidator<UpdateClientCommand>
{
    public UpdateClientValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}

internal sealed class UpdateClientHandler(IdentityDbContext db) : IRequestHandler<UpdateClientCommand, ClientDto>
{
    public async Task<ClientDto> Handle(UpdateClientCommand request, CancellationToken cancellationToken)
    {
        Client client = await db.Clients.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw IdentityErrors.NotFound("Cliente");

        string name = request.Name.Trim();
        if (await db.Clients.AnyAsync(c => c.Name == name && c.Id != request.Id, cancellationToken))
        {
            throw IdentityErrors.Conflict("Ya existe un cliente con ese nombre.");
        }

        client.Name = name;
        await db.SaveChangesAsync(cancellationToken);
        return new ClientDto(client.Id, client.Name, client.IsActive, client.CreatedAt);
    }
}

internal sealed record SetClientActiveCommand(Guid Id, bool IsActive) : IRequest<ClientDto>;

internal sealed class SetClientActiveHandler(IdentityDbContext db)
    : IRequestHandler<SetClientActiveCommand, ClientDto>
{
    public async Task<ClientDto> Handle(SetClientActiveCommand request, CancellationToken cancellationToken)
    {
        Client client = await db.Clients.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw IdentityErrors.NotFound("Cliente");
        client.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new ClientDto(client.Id, client.Name, client.IsActive, client.CreatedAt);
    }
}

internal sealed record GetClientsQuery : IRequest<IReadOnlyList<ClientDto>>;

internal sealed class GetClientsHandler(IdentityDbContext db) : IRequestHandler<GetClientsQuery, IReadOnlyList<ClientDto>>
{
    public async Task<IReadOnlyList<ClientDto>> Handle(GetClientsQuery request, CancellationToken cancellationToken)
    {
        return await db.Clients
            .OrderBy(c => c.Name)
            .Select(c => new ClientDto(c.Id, c.Name, c.IsActive, c.CreatedAt))
            .ToListAsync(cancellationToken);
    }
}

internal sealed record GetClientDetailQuery(Guid Id) : IRequest<ClientDetailResponse>;

internal sealed record ClientDetailResponse(
    ClientDto Client,
    IReadOnlyList<CompanyDto> Companies,
    IReadOnlyList<BranchDto> Branches,
    IReadOnlyList<UserSummaryDto> Admins);

internal sealed class GetClientDetailHandler(IdentityDbContext db)
    : IRequestHandler<GetClientDetailQuery, ClientDetailResponse>
{
    public async Task<ClientDetailResponse> Handle(GetClientDetailQuery request, CancellationToken cancellationToken)
    {
        Client client = await db.Clients.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw IdentityErrors.NotFound("Cliente");

        List<CompanyDto> companies = await db.Companies
            .Where(c => c.ClientId == request.Id)
            .OrderBy(c => c.Name)
            .Select(c => new CompanyDto(c.Id, c.ClientId, c.Name, c.TaxId, c.IsActive))
            .ToListAsync(cancellationToken);

        Guid[] companyIds = [.. companies.Select(c => c.Id)];
        List<BranchDto> branches = await db.Branches
            .Where(b => companyIds.Contains(b.CompanyId))
            .OrderBy(b => b.Name)
            .Select(b => new BranchDto(b.Id, b.CompanyId, b.Name, b.Address, b.IsActive))
            .ToListAsync(cancellationToken);

        Guid[] adminIds = await db.UserClientRoles
            .Where(r => r.ClientId == request.Id && r.Role == Role.ClientAdmin)
            .Select(r => r.UserId)
            .ToArrayAsync(cancellationToken);

        List<UserSummaryDto> admins = await db.Users
            .Where(u => adminIds.Contains(u.Id))
            .OrderBy(u => u.Email)
            .Select(u => new UserSummaryDto(u.Id, u.Email, u.FullName, u.IsActive))
            .ToListAsync(cancellationToken);

        ClientDto dto = new(client.Id, client.Name, client.IsActive, client.CreatedAt);
        return new ClientDetailResponse(dto, companies, branches, admins);
    }
}
