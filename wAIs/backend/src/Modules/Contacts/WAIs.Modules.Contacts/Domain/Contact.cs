namespace WAIs.Modules.Contacts.Domain;

internal sealed class Contact
{
    public Guid Id { get; set; }
    public Guid ClientId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;

    // Fiscal / identification
    public string? FiscalIdentifier { get; set; }
    public string? DocumentNumber { get; set; }
    public FiscalCondition FiscalCondition { get; set; } = FiscalCondition.ConsumidorFinal;

    // Type flags
    public bool IsCustomer { get; set; }
    public bool IsSupplier { get; set; }

    // Address
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Province { get; set; }
    public string? PostalCode { get; set; }

    // Contact info
    public string? Phone { get; set; }
    public string? MobilePhone { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }
    public string? Notes { get; set; }

    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public Guid? CreatedBy { get; set; }
    public DateTime? DeletedAt { get; set; }
    public Guid? DeletedBy { get; set; }
}
