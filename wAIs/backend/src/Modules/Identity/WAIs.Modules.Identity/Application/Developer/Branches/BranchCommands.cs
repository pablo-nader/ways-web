using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Developer.Branches;

internal sealed record CreateBranchCommand(Guid CompanyId, string Name, string? Address) : IRequest<BranchDto>;

internal sealed class CreateBranchValidator : AbstractValidator<CreateBranchCommand>
{
    public CreateBranchValidator()
    {
        RuleFor(x => x.CompanyId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Address).MaximumLength(500);
    }
}

internal sealed class CreateBranchHandler(IdentityDbContext db) : IRequestHandler<CreateBranchCommand, BranchDto>
{
    public async Task<BranchDto> Handle(CreateBranchCommand request, CancellationToken cancellationToken)
    {
        if (!await db.Companies.AnyAsync(c => c.Id == request.CompanyId, cancellationToken))
        {
            throw IdentityErrors.NotFound("Empresa");
        }

        string name = request.Name.Trim();
        if (await db.Branches.AnyAsync(
            b => b.CompanyId == request.CompanyId && b.Name == name, cancellationToken))
        {
            throw IdentityErrors.Conflict("Ya existe una sucursal con ese nombre para la empresa.");
        }

        Branch branch = new()
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            Name = name,
            Address = request.Address?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };
        db.Branches.Add(branch);
        await db.SaveChangesAsync(cancellationToken);
        return new BranchDto(branch.Id, branch.CompanyId, branch.Name, branch.Address, branch.IsActive);
    }
}

internal sealed record UpdateBranchCommand(Guid Id, string Name, string? Address) : IRequest<BranchDto>;

internal sealed class UpdateBranchValidator : AbstractValidator<UpdateBranchCommand>
{
    public UpdateBranchValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Address).MaximumLength(500);
    }
}

internal sealed class UpdateBranchHandler(IdentityDbContext db) : IRequestHandler<UpdateBranchCommand, BranchDto>
{
    public async Task<BranchDto> Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
    {
        Branch branch = await db.Branches.FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken)
            ?? throw IdentityErrors.NotFound("Sucursal");

        string name = request.Name.Trim();
        if (await db.Branches.AnyAsync(
            b => b.CompanyId == branch.CompanyId && b.Name == name && b.Id != branch.Id, cancellationToken))
        {
            throw IdentityErrors.Conflict("Ya existe una sucursal con ese nombre para la empresa.");
        }
        branch.Name = name;
        branch.Address = request.Address?.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return new BranchDto(branch.Id, branch.CompanyId, branch.Name, branch.Address, branch.IsActive);
    }
}

internal sealed record SetBranchActiveCommand(Guid Id, bool IsActive) : IRequest<BranchDto>;

internal sealed class SetBranchActiveHandler(IdentityDbContext db)
    : IRequestHandler<SetBranchActiveCommand, BranchDto>
{
    public async Task<BranchDto> Handle(SetBranchActiveCommand request, CancellationToken cancellationToken)
    {
        Branch branch = await db.Branches.FirstOrDefaultAsync(b => b.Id == request.Id, cancellationToken)
            ?? throw IdentityErrors.NotFound("Sucursal");
        branch.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new BranchDto(branch.Id, branch.CompanyId, branch.Name, branch.Address, branch.IsActive);
    }
}

internal sealed record GetBranchesByCompanyQuery(Guid CompanyId) : IRequest<IReadOnlyList<BranchDto>>;

internal sealed class GetBranchesByCompanyHandler(IdentityDbContext db)
    : IRequestHandler<GetBranchesByCompanyQuery, IReadOnlyList<BranchDto>>
{
    public async Task<IReadOnlyList<BranchDto>> Handle(
        GetBranchesByCompanyQuery request, CancellationToken cancellationToken)
    {
        return await db.Branches
            .Where(b => b.CompanyId == request.CompanyId)
            .OrderBy(b => b.Name)
            .Select(b => new BranchDto(b.Id, b.CompanyId, b.Name, b.Address, b.IsActive))
            .ToListAsync(cancellationToken);
    }
}
