namespace WAIs.Modules.Contacts.Domain;

internal sealed class SupplierExtension
{
    public Guid ContactId { get; set; }
    public ContactDaysOfWeek OrderPickupDays { get; set; } = ContactDaysOfWeek.None;
    public ContactDaysOfWeek DeliveryDays { get; set; } = ContactDaysOfWeek.None;
    public int? LeadTimeDays { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public Guid? PaymentTermId { get; set; }
    public string? Notes { get; set; }
}
