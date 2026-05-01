using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Auth.SelectBranch;

internal sealed record SelectBranchCommand(Guid UserId, Guid BranchId, string? CurrentRefreshToken)
    : IRequest<SelectBranchResult>;

internal sealed record SelectBranchResult(
    LoginResponse Response,
    string? NewRefreshToken,
    DateTime? RefreshExpiresAt);

internal sealed class SelectBranchHandler(
    IdentityDbContext db,
    IJwtService jwt,
    IUserContextQueryService contextService,
    IOptions<JwtSettings> jwtOptions)
    : IRequestHandler<SelectBranchCommand, SelectBranchResult>
{
    public async Task<SelectBranchResult> Handle(SelectBranchCommand request, CancellationToken cancellationToken)
    {
        User user = await db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken)
            ?? throw IdentityErrors.NotFound("Usuario");

        (Role primary, IReadOnlyList<BranchAccessDto> branches, IReadOnlyList<ClientAdminScopeDto> adminScopes) =
            await contextService.BuildAsync(user.Id, cancellationToken);

        if (!branches.Any(b => b.BranchId == request.BranchId))
        {
            throw IdentityErrors.Forbidden("La sucursal seleccionada no es accesible.");
        }

        string accessToken = jwt.CreateAccessToken(user, primary, request.BranchId, adminClientId: null);

        string? newRefresh = null;
        DateTime? newRefreshExpires = null;
        if (!string.IsNullOrWhiteSpace(request.CurrentRefreshToken))
        {
            string oldHash = jwt.HashRefreshToken(request.CurrentRefreshToken);
            RefreshToken? old = await db.RefreshTokens.FirstOrDefaultAsync(
                t => t.TokenHash == oldHash && t.RevokedAt == null,
                cancellationToken);
            if (old is not null)
            {
                (string token, string hash) = jwt.CreateRefreshToken();
                newRefreshExpires = DateTime.UtcNow.AddDays(jwtOptions.Value.RefreshTokenExpirationDays);
                RefreshToken replacement = new()
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    TokenHash = hash,
                    ExpiresAt = newRefreshExpires.Value,
                    CreatedAt = DateTime.UtcNow,
                };
                db.RefreshTokens.Add(replacement);
                old.RevokedAt = DateTime.UtcNow;
                old.ReplacedByTokenId = replacement.Id;
                await db.SaveChangesAsync(cancellationToken);
                newRefresh = token;
            }
        }

        MeResponse me = new(
            user.Id, user.Email, user.FullName, primary.ToString(),
            request.BranchId, null, branches, adminScopes);
        LoginResponse response = new(
            accessToken,
            jwtOptions.Value.AccessTokenExpirationMinutes * 60,
            me);

        return new SelectBranchResult(response, newRefresh, newRefreshExpires);
    }
}
