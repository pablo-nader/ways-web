namespace WAIs.Modules.Catalog.Domain;

internal sealed class PriceListItem
{
    public Guid Id { get; set; }
    public Guid PriceListId { get; set; }
    public Guid ProductId { get; set; }
    public Guid? BranchId { get; set; }
    public decimal Price { get; set; }
    public decimal? PriceBeforeRounding { get; set; }
    public DateTime LastUpdatedAt { get; set; }
    public Guid? LastUpdatedBy { get; set; }
}
