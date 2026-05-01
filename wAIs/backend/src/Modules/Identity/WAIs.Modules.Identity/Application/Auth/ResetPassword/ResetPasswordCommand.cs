using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Auth.ResetPassword;

internal sealed record ResetPasswordCommand(string Email, string Token, string NewPassword) : IRequest<Unit>;

internal sealed class ResetPasswordValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Token).NotEmpty();
        RuleFor(x => x.NewPassword).NotEmpty().MinimumLength(8).MaximumLength(200);
    }
}

internal sealed class ResetPasswordHandler(IdentityDbContext db, IPasswordHasher hasher)
    : IRequestHandler<ResetPasswordCommand, Unit>
{
    public async Task<Unit> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
    {
        string normalized = request.Email.Trim().ToLowerInvariant();
        User? user = await db.Users.FirstOrDefaultAsync(u => u.Email == normalized, cancellationToken);
        if (user is null
            || string.IsNullOrEmpty(user.PasswordResetTokenHash)
            || !user.PasswordResetExpiresAt.HasValue
            || user.PasswordResetExpiresAt.Value <= DateTime.UtcNow)
        {
            throw IdentityErrors.InvalidResetToken();
        }

        string providedHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(request.Token)));
        if (!CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(providedHash),
            Encoding.UTF8.GetBytes(user.PasswordResetTokenHash)))
        {
            throw IdentityErrors.InvalidResetToken();
        }

        user.PasswordHash = hasher.Hash(request.NewPassword);
        user.PasswordResetTokenHash = null;
        user.PasswordResetExpiresAt = null;
        user.UpdatedAt = DateTime.UtcNow;

        List<RefreshToken> active = await db.RefreshTokens
            .Where(t => t.UserId == user.Id && t.RevokedAt == null)
            .ToListAsync(cancellationToken);
        foreach (RefreshToken t in active)
        {
            t.RevokedAt = DateTime.UtcNow;
        }

        await db.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
