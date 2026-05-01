namespace WAIs.Modules.Identity.Domain;

internal sealed class UserClientRole
{
    public Guid UserId { get; set; }
    public Guid ClientId { get; set; }
    public Role Role { get; set; }
    public DateTime GrantedAt { get; set; }
    public Guid? GrantedByUserId { get; set; }
}
