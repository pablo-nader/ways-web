namespace WAIs.Modules.Catalog.Domain;

internal sealed class PriceListItemHistory
{
    public Guid Id { get; set; }
    public Guid PriceListId { get; set; }
    public Guid ProductId { get; set; }
    public Guid? BranchId { get; set; }
    public decimal? PriceOld { get; set; }
    public decimal PriceNew { get; set; }
    public DateTime ChangedAt { get; set; }
    public Guid? ChangedBy { get; set; }
}
