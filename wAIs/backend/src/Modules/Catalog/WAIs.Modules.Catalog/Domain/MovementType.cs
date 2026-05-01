namespace WAIs.Modules.Catalog.Domain;

/// <summary>Type of stock movement.</summary>
public enum MovementType
{
    /// <summary>Initial entry (alta de stock).</summary>
    InitialEntry = 0,
    /// <summary>Manual entry (ajuste positivo).</summary>
    ManualIn = 1,
    /// <summary>Manual exit (ajuste negativo).</summary>
    ManualOut = 2,
    /// <summary>Reception from a purchase order (future).</summary>
    PurchaseReceipt = 10,
    /// <summary>Egress from a sale (future).</summary>
    SaleOut = 11,
    /// <summary>Transfer between branches (future).</summary>
    Transfer = 12,
}
