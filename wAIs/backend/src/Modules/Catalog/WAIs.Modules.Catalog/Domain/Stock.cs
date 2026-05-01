namespace WAIs.Modules.Catalog.Domain;

internal sealed class Stock
{
    public Guid ProductId { get; set; }
    public Guid BranchId { get; set; }
    public decimal Quantity { get; set; }
    public DateTime LastUpdatedAt { get; set; }
}
