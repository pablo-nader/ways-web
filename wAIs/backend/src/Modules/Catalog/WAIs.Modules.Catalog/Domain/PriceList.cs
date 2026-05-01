namespace WAIs.Modules.Catalog.Domain;

internal sealed class PriceList
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsDefault { get; set; }
    public decimal DefaultMarginPercent { get; set; }
    public decimal? RoundingAmount { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
}
