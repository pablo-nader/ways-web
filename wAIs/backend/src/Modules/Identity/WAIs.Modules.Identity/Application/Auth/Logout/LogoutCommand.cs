using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Auth.Logout;

internal sealed record LogoutCommand(string? RefreshToken) : IRequest<Unit>;

internal sealed class LogoutHandler(IdentityDbContext db, IJwtService jwt)
    : IRequestHandler<LogoutCommand, Unit>
{
    public async Task<Unit> Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            return Unit.Value;
        }

        string hash = jwt.HashRefreshToken(request.RefreshToken);
        RefreshToken? token = await db.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);

        if (token is not null && !token.RevokedAt.HasValue)
        {
            token.RevokedAt = DateTime.UtcNow;
            await db.SaveChangesAsync(cancellationToken);
        }

        return Unit.Value;
    }
}
