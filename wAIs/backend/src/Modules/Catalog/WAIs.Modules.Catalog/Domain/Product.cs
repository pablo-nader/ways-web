namespace WAIs.Modules.Catalog.Domain;

internal sealed class Product
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public Guid UnitOfMeasureId { get; set; }
    public Guid PresentationId { get; set; }
    public decimal QuantityPerPresentation { get; set; }
    public Guid BusinessUnitId { get; set; }
    public Guid TaxRateId { get; set; }
    public bool IsActive { get; set; } = true;
    public bool TracksStock { get; set; } = true;
    public bool IsWeightVariable { get; set; }
    public decimal MinimumStock { get; set; }
    public decimal MinimumOrderQuantity { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
}
