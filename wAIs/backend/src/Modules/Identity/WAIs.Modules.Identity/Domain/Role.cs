namespace WAIs.Modules.Identity.Domain;

/// <summary>User role inside the WAIs tenancy hierarchy.</summary>
public enum Role
{
    /// <summary>Internal product/operations team — global access.</summary>
    Developer = 0,
    /// <summary>Owns a Client and manages its operational users.</summary>
    ClientAdmin = 1,
    /// <summary>Manages a Company.</summary>
    CompanyAdmin = 2,
    /// <summary>Manages a Branch.</summary>
    BranchManager = 3,
    /// <summary>Operational supervisor at a branch.</summary>
    Supervisor = 4,
    /// <summary>Cashier role at a branch.</summary>
    Cashier = 5,
    /// <summary>Read-only access.</summary>
    Viewer = 6,
}
