using MediatR;
using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Auth.Me;

internal sealed record GetMeQuery(Guid UserId, Guid? SelectedBranchId, Guid? SelectedAdminClientId)
    : IRequest<MeResponse>;

internal sealed class GetMeHandler(IdentityDbContext db, IUserContextQueryService contextService)
    : IRequestHandler<GetMeQuery, MeResponse>
{
    public async Task<MeResponse> Handle(GetMeQuery request, CancellationToken cancellationToken)
    {
        User user = await db.Users.FirstOrDefaultAsync(u => u.Id == request.UserId, cancellationToken)
            ?? throw IdentityErrors.NotFound("Usuario");

        (Role primary, IReadOnlyList<BranchAccessDto> branches, IReadOnlyList<ClientAdminScopeDto> adminScopes) =
            await contextService.BuildAsync(user.Id, cancellationToken);

        return new MeResponse(
            user.Id, user.Email, user.FullName, primary.ToString(),
            request.SelectedBranchId, request.SelectedAdminClientId, branches, adminScopes);
    }
}
