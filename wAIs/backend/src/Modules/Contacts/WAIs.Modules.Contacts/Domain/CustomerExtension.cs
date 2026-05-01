namespace WAIs.Modules.Contacts.Domain;

internal sealed class CustomerExtension
{
    public Guid ContactId { get; set; }
    public Guid? CustomerCategoryId { get; set; }
    public Guid? DefaultPriceListId { get; set; }
    public Guid? PaymentTermId { get; set; }
    public decimal? CreditLimit { get; set; }
    public string? InstagramUrl { get; set; }
    public string? FacebookUrl { get; set; }
    public string? WhatsAppNumber { get; set; }
    public string? TikTokUrl { get; set; }
    public string? OtherSocialMedia { get; set; }
    public string? InvoicingNotes { get; set; }
}
