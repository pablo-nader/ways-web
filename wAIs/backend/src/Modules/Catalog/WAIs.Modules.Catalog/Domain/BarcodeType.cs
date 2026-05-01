namespace WAIs.Modules.Catalog.Domain;

/// <summary>Type of barcode stored against a product.</summary>
public enum BarcodeType
{
    /// <summary>EAN-8.</summary>
    Ean8 = 0,
    /// <summary>EAN-13.</summary>
    Ean13 = 1,
    /// <summary>Code 128.</summary>
    Code128 = 2,
    /// <summary>Custom internal code.</summary>
    Custom = 3,
    /// <summary>Scale-printed barcode (variable weight/price).</summary>
    Scale = 4,
}
