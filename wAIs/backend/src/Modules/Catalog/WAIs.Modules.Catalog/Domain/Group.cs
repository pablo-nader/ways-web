namespace WAIs.Modules.Catalog.Domain;

internal sealed class Group
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public Guid? ParentGroupId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
}
