namespace WAIs.Modules.Contacts.Domain;

/// <summary>
/// Link between a Catalog product and a supplier Contact (one with IsSupplier=true).
/// Composite primary key (<see cref="ProductId"/>, <see cref="SupplierId"/>).
/// </summary>
internal sealed class ProductSupplier
{
    public Guid ProductId { get; set; }
    public Guid SupplierId { get; set; }
    public Guid ClientId { get; set; }
    public string? SupplierProductCode { get; set; }
    public decimal? CostPrice { get; set; }
    public bool IsPreferred { get; set; }
    public int? LeadTimeDays { get; set; }
    public DateTime? LastPurchaseDate { get; set; }
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
}
