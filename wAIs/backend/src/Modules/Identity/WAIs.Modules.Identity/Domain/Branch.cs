namespace WAIs.Modules.Identity.Domain;

internal sealed class Branch
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public bool AllowNegativeStock { get; set; }
    public DateTime CreatedAt { get; set; }
}
