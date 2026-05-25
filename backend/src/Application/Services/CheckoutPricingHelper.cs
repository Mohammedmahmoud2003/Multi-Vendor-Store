using Microsoft.Extensions.Options;
using MultiVendorECommerce.Application.Settings;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Application.Services;

internal sealed class CheckoutPricingResult
{
    public decimal SubTotal { get; init; }
    public decimal DiscountAmount { get; init; }
    public decimal TaxAmount { get; init; }
    public decimal ShippingAmount { get; init; }
    public decimal TotalAmount { get; init; }
    public string? AppliedCouponCode { get; init; }
    public string? CouponMessage { get; init; }
    public bool WaivesShipping { get; init; }
}

internal static class CheckoutPricingHelper
{
    public static decimal CalculateDiscount(Coupon coupon, decimal subTotal)
    {
        decimal discount = coupon.DiscountType switch
        {
            DiscountType.Percentage => subTotal * (coupon.DiscountValue / 100m),
            DiscountType.FixedAmount => coupon.DiscountValue,
            _ => 0m
        };

        if (coupon.MaximumDiscountAmount.HasValue)
        {
            discount = Math.Min(discount, coupon.MaximumDiscountAmount.Value);
        }

        return Math.Min(discount, subTotal);
    }

    public static CheckoutPricingResult Calculate(
        decimal subTotal,
        Coupon? coupon,
        bool waivesShipping,
        string? couponMessage,
        CheckoutSettings settings)
    {
        var discount = coupon is null ? 0m : CalculateDiscount(coupon, subTotal);
        var taxableBase = Math.Max(0m, subTotal - discount);
        var tax = Math.Round(taxableBase * (settings.TaxRatePercent / 100m), 2, MidpointRounding.AwayFromZero);

        var shipping = waivesShipping || subTotal >= settings.FreeShippingMinimumSubtotal
            ? 0m
            : settings.StandardShippingAmount;

        var total = taxableBase + tax + shipping;

        return new CheckoutPricingResult
        {
            SubTotal = subTotal,
            DiscountAmount = discount,
            TaxAmount = tax,
            ShippingAmount = shipping,
            TotalAmount = total,
            AppliedCouponCode = coupon?.Code,
            CouponMessage = couponMessage,
            WaivesShipping = waivesShipping
        };
    }

    public static (decimal SellerDiscount, decimal SellerTax, decimal SellerShipping) AllocateSellerTotals(
        decimal sellerSubTotal,
        decimal orderSubTotal,
        decimal totalDiscount,
        decimal totalTax,
        decimal totalShipping)
    {
        if (orderSubTotal <= 0)
        {
            return (0m, 0m, 0m);
        }

        var ratio = sellerSubTotal / orderSubTotal;
        var discount = Math.Round(totalDiscount * ratio, 2, MidpointRounding.AwayFromZero);
        var tax = Math.Round(totalTax * ratio, 2, MidpointRounding.AwayFromZero);
        var shipping = Math.Round(totalShipping * ratio, 2, MidpointRounding.AwayFromZero);
        return (discount, tax, shipping);
    }
}
