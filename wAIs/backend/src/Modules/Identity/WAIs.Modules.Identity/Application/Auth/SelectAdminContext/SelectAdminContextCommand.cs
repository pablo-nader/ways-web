using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Auth;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Auth.SelectAdminContext;

internal sealed record SelectAdminContextCommand(Guid UserId, Guid ClientId) : IRequest<LoginResponse>;

internal sealed class SelectAdminContextHandler(
    IdentityDbContext db,
    IJwtService jwt,
    IUserContextQueryService contextService,
    IOptions<JwtSettings> jwtOptions)
    : IRequestHandler<SelectAdminContextCommand, LoginResponse>
{
    public async Task<LoginResponse> Handle(SelectAdminContextCommand request, CancellationToken cancellationToken)
    {
        User user = await db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken)
            ?? throw IdentityErrors.NotFound("Usuario");

        (Role primary, IReadOnlyList<BranchAccessDto> branches, IReadOnlyList<ClientAdminScopeDto> adminScopes) =
            await contextService.BuildAsync(user.Id, cancellationToken);

        bool authorized = primary == Role.Developer
            ? await db.Clients.AnyAsync(c => c.Id == request.ClientId, cancellationToken)
            : adminScopes.Any(s => s.ClientId == request.ClientId);

        if (!authorized)
        {
            throw IdentityErrors.Forbidden("No tenés permisos sobre el cliente seleccionado.");
        }

        string accessToken = jwt.CreateAccessToken(user, primary, branchId: null, adminClientId: request.ClientId);

        MeResponse me = new(
            user.Id, user.Email, user.FullName, primary.ToString(),
            null, request.ClientId, branches, adminScopes);
        return new LoginResponse(
            accessToken,
            jwtOptions.Value.AccessTokenExpirationMinutes * 60,
            me);
    }
}
