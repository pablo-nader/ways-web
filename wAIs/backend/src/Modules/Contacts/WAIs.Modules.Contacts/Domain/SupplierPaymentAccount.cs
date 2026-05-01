namespace WAIs.Modules.Contacts.Domain;

internal sealed class SupplierPaymentAccount
{
    public Guid Id { get; set; }
    public Guid ContactId { get; set; }
    public PaymentAccountType AccountType { get; set; }
    public string AccountValue { get; set; } = string.Empty;
    public string? BankName { get; set; }
    public string? HolderName { get; set; }
    public string? HolderFiscalId { get; set; }
    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
}
