using System.Security.Cryptography;
using System.Text;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Email;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Auth.ForgotPassword;

internal sealed record ForgotPasswordCommand(string Email) : IRequest<Unit>;

internal sealed class ForgotPasswordValidator : AbstractValidator<ForgotPasswordCommand>
{
    public ForgotPasswordValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
    }
}

internal sealed class ForgotPasswordHandler(IdentityDbContext db, IEmailService email)
    : IRequestHandler<ForgotPasswordCommand, Unit>
{
    public async Task<Unit> Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
    {
        string normalized = request.Email.Trim().ToLowerInvariant();
        User? user = await db.Users.FirstOrDefaultAsync(u => u.Email == normalized, cancellationToken);
        if (user is null || !user.IsActive)
        {
            return Unit.Value;
        }

        byte[] tokenBytes = RandomNumberGenerator.GetBytes(32);
        string token = Convert.ToBase64String(tokenBytes);
        string tokenHash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

        user.PasswordResetTokenHash = tokenHash;
        user.PasswordResetExpiresAt = DateTime.UtcNow.AddHours(1);
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        await email.SendPasswordResetAsync(user.Email, user.FullName, token, cancellationToken);
        return Unit.Value;
    }
}
