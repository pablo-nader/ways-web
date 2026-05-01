using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Auth.Register;

internal sealed record RegisterCommand(string Email, string Password, string FullName) : IRequest<MeResponse>;

internal sealed class RegisterValidator : AbstractValidator<RegisterCommand>
{
    public RegisterValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(200);
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(200);
    }
}

internal sealed class RegisterHandler(
    IdentityDbContext db,
    IPasswordHasher hasher)
    : IRequestHandler<RegisterCommand, MeResponse>
{
    public async Task<MeResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        string email = request.Email.Trim().ToLowerInvariant();
        bool exists = await db.Users.AnyAsync(u => u.Email == email, cancellationToken);
        if (exists)
        {
            throw IdentityErrors.EmailAlreadyExists();
        }

        User user = new()
        {
            Id = Guid.NewGuid(),
            Email = email,
            PasswordHash = hasher.Hash(request.Password),
            FullName = request.FullName.Trim(),
            IsActive = true,
            EmailVerified = false,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
        };
        db.Users.Add(user);
        await db.SaveChangesAsync(cancellationToken);

        return new MeResponse(
            user.Id, user.Email, user.FullName, Role.Viewer.ToString(),
            null, null,
            Array.Empty<BranchAccessDto>(),
            Array.Empty<ClientAdminScopeDto>());
    }
}
