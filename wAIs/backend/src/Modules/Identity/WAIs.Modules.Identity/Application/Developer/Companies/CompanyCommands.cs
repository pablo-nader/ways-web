using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Developer.Companies;

internal sealed record CreateCompanyCommand(Guid ClientId, string Name, string? TaxId) : IRequest<CompanyDto>;

internal sealed class CreateCompanyValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyValidator()
    {
        RuleFor(x => x.ClientId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TaxId).MaximumLength(50);
    }
}

internal sealed class CreateCompanyHandler(IdentityDbContext db) : IRequestHandler<CreateCompanyCommand, CompanyDto>
{
    public async Task<CompanyDto> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        if (!await db.Clients.AnyAsync(c => c.Id == request.ClientId, cancellationToken))
        {
            throw IdentityErrors.NotFound("Cliente");
        }

        string name = request.Name.Trim();
        if (await db.Companies.AnyAsync(
            c => c.ClientId == request.ClientId && c.Name == name, cancellationToken))
        {
            throw IdentityErrors.Conflict("Ya existe una empresa con ese nombre para el cliente.");
        }

        Company company = new()
        {
            Id = Guid.NewGuid(),
            ClientId = request.ClientId,
            Name = name,
            TaxId = request.TaxId?.Trim(),
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
        };
        db.Companies.Add(company);
        await db.SaveChangesAsync(cancellationToken);
        return new CompanyDto(company.Id, company.ClientId, company.Name, company.TaxId, company.IsActive);
    }
}

internal sealed record UpdateCompanyCommand(Guid Id, string Name, string? TaxId) : IRequest<CompanyDto>;

internal sealed class UpdateCompanyValidator : AbstractValidator<UpdateCompanyCommand>
{
    public UpdateCompanyValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TaxId).MaximumLength(50);
    }
}

internal sealed class UpdateCompanyHandler(IdentityDbContext db) : IRequestHandler<UpdateCompanyCommand, CompanyDto>
{
    public async Task<CompanyDto> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        Company company = await db.Companies.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw IdentityErrors.NotFound("Empresa");
        string name = request.Name.Trim();
        if (await db.Companies.AnyAsync(
            c => c.ClientId == company.ClientId && c.Name == name && c.Id != company.Id, cancellationToken))
        {
            throw IdentityErrors.Conflict("Ya existe una empresa con ese nombre para el cliente.");
        }
        company.Name = name;
        company.TaxId = request.TaxId?.Trim();
        await db.SaveChangesAsync(cancellationToken);
        return new CompanyDto(company.Id, company.ClientId, company.Name, company.TaxId, company.IsActive);
    }
}

internal sealed record SetCompanyActiveCommand(Guid Id, bool IsActive) : IRequest<CompanyDto>;

internal sealed class SetCompanyActiveHandler(IdentityDbContext db)
    : IRequestHandler<SetCompanyActiveCommand, CompanyDto>
{
    public async Task<CompanyDto> Handle(SetCompanyActiveCommand request, CancellationToken cancellationToken)
    {
        Company company = await db.Companies.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw IdentityErrors.NotFound("Empresa");
        company.IsActive = request.IsActive;
        await db.SaveChangesAsync(cancellationToken);
        return new CompanyDto(company.Id, company.ClientId, company.Name, company.TaxId, company.IsActive);
    }
}

internal sealed record GetCompaniesByClientQuery(Guid ClientId) : IRequest<IReadOnlyList<CompanyDto>>;

internal sealed class GetCompaniesByClientHandler(IdentityDbContext db)
    : IRequestHandler<GetCompaniesByClientQuery, IReadOnlyList<CompanyDto>>
{
    public async Task<IReadOnlyList<CompanyDto>> Handle(
        GetCompaniesByClientQuery request, CancellationToken cancellationToken)
    {
        return await db.Companies
            .Where(c => c.ClientId == request.ClientId)
            .OrderBy(c => c.Name)
            .Select(c => new CompanyDto(c.Id, c.ClientId, c.Name, c.TaxId, c.IsActive))
            .ToListAsync(cancellationToken);
    }
}
