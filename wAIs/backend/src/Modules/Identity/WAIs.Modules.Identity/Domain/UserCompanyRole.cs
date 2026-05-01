namespace WAIs.Modules.Identity.Domain;

internal sealed class UserCompanyRole
{
    public Guid UserId { get; set; }
    public Guid CompanyId { get; set; }
    public Role Role { get; set; }
    public DateTime GrantedAt { get; set; }
    public Guid? GrantedByUserId { get; set; }
}
