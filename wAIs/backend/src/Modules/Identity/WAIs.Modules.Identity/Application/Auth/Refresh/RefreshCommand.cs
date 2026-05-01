using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Auth.Refresh;

internal sealed record RefreshCommand(string RefreshToken, Guid? CurrentBranchId, Guid? CurrentAdminClientId)
    : IRequest<RefreshResult>;

internal sealed record RefreshResult(LoginResponse Response, string NewRefreshToken, DateTime ExpiresAt);

internal sealed class RefreshHandler(
    IdentityDbContext db,
    IJwtService jwt,
    IUserContextQueryService contextService,
    IOptions<JwtSettings> jwtOptions)
    : IRequestHandler<RefreshCommand, RefreshResult>
{
    public async Task<RefreshResult> Handle(RefreshCommand request, CancellationToken cancellationToken)
    {
        string hash = jwt.HashRefreshToken(request.RefreshToken);
        RefreshToken? token = await db.RefreshTokens
            .FirstOrDefaultAsync(t => t.TokenHash == hash, cancellationToken);

        if (token is null || token.RevokedAt.HasValue || token.ExpiresAt <= DateTime.UtcNow)
        {
            throw IdentityErrors.InvalidRefreshToken();
        }

        User? user = await db.Users.FirstOrDefaultAsync(u => u.Id == token.UserId, cancellationToken);
        if (user is null || !user.IsActive)
        {
            throw IdentityErrors.InvalidRefreshToken();
        }

        (Role primary, IReadOnlyList<BranchAccessDto> branches, IReadOnlyList<ClientAdminScopeDto> adminScopes) =
            await contextService.BuildAsync(user.Id, cancellationToken);

        Guid? branchId = request.CurrentBranchId.HasValue
            && branches.Any(b => b.BranchId == request.CurrentBranchId.Value)
                ? request.CurrentBranchId
                : null;

        Guid? adminClientId = request.CurrentAdminClientId.HasValue
            && (primary == Role.Developer || adminScopes.Any(s => s.ClientId == request.CurrentAdminClientId.Value))
                ? request.CurrentAdminClientId
                : null;

        string accessToken = jwt.CreateAccessToken(user, primary, branchId, adminClientId);
        (string newRefresh, string newHash) = jwt.CreateRefreshToken();
        DateTime expiresAt = DateTime.UtcNow.AddDays(jwtOptions.Value.RefreshTokenExpirationDays);

        RefreshToken replacement = new()
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = newHash,
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow,
        };
        db.RefreshTokens.Add(replacement);

        token.RevokedAt = DateTime.UtcNow;
        token.ReplacedByTokenId = replacement.Id;
        await db.SaveChangesAsync(cancellationToken);

        MeResponse me = new(
            user.Id, user.Email, user.FullName, primary.ToString(),
            branchId, adminClientId, branches, adminScopes);
        LoginResponse response = new(
            accessToken,
            jwtOptions.Value.AccessTokenExpirationMinutes * 60,
            me);

        return new RefreshResult(response, newRefresh, expiresAt);
    }
}
