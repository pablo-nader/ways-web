using Microsoft.EntityFrameworkCore;
using WAIs.Modules.Identity.Application.Dtos;
using WAIs.Modules.Identity.Domain;
using WAIs.Modules.Identity.Infrastructure.Persistence;

namespace WAIs.Modules.Identity.Application.Auth;

internal interface IUserContextQueryService
{
    Task<(Role PrimaryRole, IReadOnlyList<BranchAccessDto> Branches, IReadOnlyList<ClientAdminScopeDto> AdminScopes)>
        BuildAsync(Guid userId, CancellationToken ct);
}

internal sealed class UserContextQueryService(IdentityDbContext db) : IUserContextQueryService
{
    public async Task<(Role PrimaryRole, IReadOnlyList<BranchAccessDto> Branches, IReadOnlyList<ClientAdminScopeDto> AdminScopes)>
        BuildAsync(Guid userId, CancellationToken ct)
    {
        List<UserClientRole> clientRoles = await db.UserClientRoles
            .Where(r => r.UserId == userId)
            .ToListAsync(ct);

        List<UserCompanyRole> companyRoles = await db.UserCompanyRoles
            .Where(r => r.UserId == userId)
            .ToListAsync(ct);

        List<UserBranchRole> branchRoles = await db.UserBranchRoles
            .Where(r => r.UserId == userId)
            .ToListAsync(ct);

        Role primary = ResolvePrimaryRole(clientRoles, companyRoles, branchRoles);

        List<ClientAdminScopeDto> adminScopes = [];
        if (clientRoles.Any(r => r.Role == Role.ClientAdmin))
        {
            Guid[] clientIds = [.. clientRoles.Where(r => r.Role == Role.ClientAdmin).Select(r => r.ClientId)];
            List<Client> clients = await db.Clients
                .Where(c => clientIds.Contains(c.Id))
                .ToListAsync(ct);
            adminScopes = [.. clients.Select(c => new ClientAdminScopeDto(c.Id, c.Name))];
        }

        List<BranchAccessDto> branches = await BuildAccessibleBranchesAsync(
            primary, clientRoles, companyRoles, branchRoles, ct);

        return (primary, branches, adminScopes);
    }

    private async Task<List<BranchAccessDto>> BuildAccessibleBranchesAsync(
        Role primary,
        List<UserClientRole> clientRoles,
        List<UserCompanyRole> companyRoles,
        List<UserBranchRole> branchRoles,
        CancellationToken ct)
    {
        IQueryable<Branch> branchQuery = db.Branches.Where(b => b.IsActive);

        if (primary != Role.Developer)
        {
            Guid[] clientIds = [.. clientRoles.Select(r => r.ClientId)];
            Guid[] companyIds = [.. companyRoles.Select(r => r.CompanyId)];
            Guid[] branchIds = [.. branchRoles.Select(r => r.BranchId)];

            branchQuery = branchQuery.Where(b =>
                branchIds.Contains(b.Id) ||
                companyIds.Contains(b.CompanyId) ||
                db.Companies.Any(c => c.Id == b.CompanyId && clientIds.Contains(c.ClientId)));
        }

        var rows = await (
            from b in branchQuery
            join co in db.Companies on b.CompanyId equals co.Id
            join cl in db.Clients on co.ClientId equals cl.Id
            select new
            {
                b.Id,
                BranchName = b.Name,
                CompanyId = co.Id,
                CompanyName = co.Name,
                ClientId = cl.Id,
                ClientName = cl.Name,
            }).ToListAsync(ct);

        return [.. rows.Select(r =>
        {
            string role = ResolveBranchRole(
                r.Id, r.CompanyId, r.ClientId,
                clientRoles, companyRoles, branchRoles, primary).ToString();
            return new BranchAccessDto(r.Id, r.BranchName, r.CompanyId, r.CompanyName, r.ClientId, r.ClientName, role);
        })];
    }

    private static Role ResolvePrimaryRole(
        List<UserClientRole> clientRoles,
        List<UserCompanyRole> companyRoles,
        List<UserBranchRole> branchRoles)
    {
        if (clientRoles.Any(r => r.Role == Role.Developer))
        {
            return Role.Developer;
        }

        if (clientRoles.Any(r => r.Role == Role.ClientAdmin))
        {
            return Role.ClientAdmin;
        }

        Role[] all =
        [
            .. clientRoles.Select(r => r.Role),
            .. companyRoles.Select(r => r.Role),
            .. branchRoles.Select(r => r.Role),
        ];

        return all.Length == 0 ? Role.Viewer : all.Min();
    }

    private static Role ResolveBranchRole(
        Guid branchId,
        Guid companyId,
        Guid clientId,
        List<UserClientRole> clientRoles,
        List<UserCompanyRole> companyRoles,
        List<UserBranchRole> branchRoles,
        Role primary)
    {
        if (primary == Role.Developer)
        {
            return Role.Developer;
        }

        Role? branchRole = branchRoles.FirstOrDefault(r => r.BranchId == branchId)?.Role;
        if (branchRole.HasValue)
        {
            return branchRole.Value;
        }

        Role? companyRole = companyRoles.FirstOrDefault(r => r.CompanyId == companyId)?.Role;
        if (companyRole.HasValue)
        {
            return companyRole.Value;
        }

        Role? clientRole = clientRoles.FirstOrDefault(r => r.ClientId == clientId)?.Role;
        return clientRole ?? Role.Viewer;
    }
}
