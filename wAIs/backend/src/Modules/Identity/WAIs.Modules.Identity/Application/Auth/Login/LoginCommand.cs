using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Auth.Login;

internal sealed record LoginCommand(string Email, string Password) : IRequest<LoginResult>;

internal sealed record LoginResult(LoginResponse Response, string RefreshToken, DateTime RefreshTokenExpiresAt);

internal sealed class LoginValidator : AbstractValidator<LoginCommand>
{
    public LoginValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(200);
    }
}

internal sealed class LoginHandler(
    IdentityDbContext db,
    IPasswordHasher hasher,
    IJwtService jwt,
    IUserContextQueryService contextService,
    Microsoft.Extensions.Options.IOptions<JwtSettings> jwtOptions)
    : IRequestHandler<LoginCommand, LoginResult>
{
    public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        string normalizedEmail = request.Email.Trim().ToLowerInvariant();
        User? user = await db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (user is null || !hasher.Verify(request.Password, user.PasswordHash))
        {
            throw IdentityErrors.InvalidCredentials();
        }

        if (!user.IsActive)
        {
            throw IdentityErrors.UserInactive();
        }

        (Role primary, IReadOnlyList<BranchAccessDto> branches, IReadOnlyList<ClientAdminScopeDto> adminScopes) =
            await contextService.BuildAsync(user.Id, cancellationToken);

        string accessToken = jwt.CreateAccessToken(user, primary, branchId: null, adminClientId: null);
        (string refresh, string refreshHash) = jwt.CreateRefreshToken();

        DateTime expiresAt = DateTime.UtcNow.AddDays(jwtOptions.Value.RefreshTokenExpirationDays);
        db.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            TokenHash = refreshHash,
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow,
        });
        await db.SaveChangesAsync(cancellationToken);

        MeResponse me = new(
            user.Id, user.Email, user.FullName, primary.ToString(),
            null, null, branches, adminScopes);

        LoginResponse response = new(
            accessToken,
            jwtOptions.Value.AccessTokenExpirationMinutes * 60,
            me);

        return new LoginResult(response, refresh, expiresAt);
    }
}
