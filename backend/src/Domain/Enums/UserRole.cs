namespace MultiVendorECommerce.Domain.Enums;

public static class UserRoles
{
    public const string Admin = "Admin";
    public const string Seller = "Seller";
    /// <summary>Backward-compatible alias for Seller role.</summary>
    public const string Vendor = Seller;
    public const string Customer = "Customer";
}
