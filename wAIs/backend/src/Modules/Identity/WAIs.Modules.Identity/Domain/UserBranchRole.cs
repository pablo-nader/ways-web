namespace WAIs.Modules.Identity.Domain;

internal sealed class UserBranchRole
{
    public Guid UserId { get; set; }
    public Guid BranchId { get; set; }
    public Role Role { get; set; }
    public DateTime GrantedAt { get; set; }
    public Guid? GrantedByUserId { get; set; }
}
