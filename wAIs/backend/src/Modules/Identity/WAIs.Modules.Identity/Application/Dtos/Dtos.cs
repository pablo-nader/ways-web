namespace WAIs.Modules.Identity.Application.Dtos;

internal sealed record LoginResponse(
    string AccessToken,
    int ExpiresInSeconds,
    MeResponse User);

internal sealed record MeResponse(
    Guid UserId,
    string Email,
    string FullName,
    string PrimaryRole,
    Guid? SelectedBranchId,
    Guid? SelectedAdminClientId,
    IReadOnlyList<BranchAccessDto> AccessibleBranches,
    IReadOnlyList<ClientAdminScopeDto> AdminClientScopes);

internal sealed record BranchAccessDto(
    Guid BranchId,
    string BranchName,
    Guid CompanyId,
    string CompanyName,
    Guid ClientId,
    string ClientName,
    string Role);

internal sealed record ClientAdminScopeDto(
    Guid ClientId,
    string ClientName);

internal sealed record ClientDto(
    Guid Id,
    string Name,
    bool IsActive,
    DateTime CreatedAt);

internal sealed record CompanyDto(
    Guid Id,
    Guid ClientId,
    string Name,
    string? TaxId,
    bool IsActive);

internal sealed record BranchDto(
    Guid Id,
    Guid CompanyId,
    string Name,
    string? Address,
    bool IsActive);

internal sealed record UserSummaryDto(
    Guid Id,
    string Email,
    string FullName,
    bool IsActive);

internal sealed record ClientUserDto(
    Guid UserId,
    string Email,
    string FullName,
    bool IsActive,
    IReadOnlyList<UserBranchAssignmentDto> BranchAssignments);

internal sealed record UserBranchAssignmentDto(
    Guid BranchId,
    string BranchName,
    Guid CompanyId,
    string CompanyName,
    string Role);
