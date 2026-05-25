namespace MultiVendorECommerce.Application.Settings;

public class CheckoutSettings
{
    public const string SectionName = "Checkout";

    public decimal TaxRatePercent { get; set; } = 8.25m;
    public decimal StandardShippingAmount { get; set; } = 9.99m;
    public decimal FreeShippingMinimumSubtotal { get; set; } = 100m;
    public string FreeShippingCouponCode { get; set; } = "FREESHIP";
}
