using Microsoft.Extensions.Options;
using MultiVendorECommerce.Application.DTOs.Coupons;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Application.Settings;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class CouponService : ICouponService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly CheckoutSettings _settings;

    public CouponService(IUnitOfWork unitOfWork, IOptions<CheckoutSettings> settings)
    {
        _unitOfWork = unitOfWork;
        _settings = settings.Value;
    }

    public async Task<CouponValidationResultDto> ValidateAsync(
        ValidateCouponDto request,
        CancellationToken cancellationToken = default)
    {
        var (coupon, discount, waivesShipping, message) = await ResolveCouponAsync(
            request.Code,
            request.SubTotal,
            cancellationToken);

        if (coupon is null)
        {
            return new CouponValidationResultDto
            {
                IsValid = false,
                Code = request.Code.Trim().ToUpperInvariant(),
                Message = message
            };
        }

        return new CouponValidationResultDto
        {
            IsValid = true,
            Code = coupon.Code,
            Name = coupon.Name,
            DiscountAmount = discount,
            WaivesShipping = waivesShipping,
            Message = message
        };
    }

    public async Task<(Coupon? Coupon, decimal DiscountAmount, bool WaivesShipping, string Message)> ResolveCouponAsync(
        string? couponCode,
        decimal subTotal,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(couponCode))
        {
            return (null, 0m, false, string.Empty);
        }

        var code = couponCode.Trim().ToUpperInvariant();
        var coupons = await _unitOfWork.Coupons.FindAsync(
            c => c.Code.ToUpper() == code && !c.IsDeleted,
            cancellationToken);

        var coupon = coupons.FirstOrDefault();
        if (coupon is null)
        {
            return (null, 0m, false, "Invalid promo code.");
        }

        var now = DateTime.UtcNow;
        if (!coupon.IsActive)
        {
            return (null, 0m, false, "This promo code is no longer active.");
        }

        if (now < coupon.ValidFrom || now > coupon.ValidTo)
        {
            return (null, 0m, false, "This promo code has expired.");
        }

        if (coupon.UsageLimit.HasValue && coupon.UsedCount >= coupon.UsageLimit.Value)
        {
            return (null, 0m, false, "This promo code has reached its usage limit.");
        }

        if (coupon.MinimumOrderAmount.HasValue && subTotal < coupon.MinimumOrderAmount.Value)
        {
            return (null, 0m, false,
                $"Minimum order amount of {coupon.MinimumOrderAmount.Value:C} required for this code.");
        }

        var waivesShipping = string.Equals(code, _settings.FreeShippingCouponCode, StringComparison.OrdinalIgnoreCase);
        var discount = waivesShipping && coupon.DiscountValue > 0
            ? Math.Min(coupon.DiscountValue, _settings.StandardShippingAmount)
            : CheckoutPricingHelper.CalculateDiscount(coupon, subTotal);

        if (!waivesShipping && discount <= 0)
        {
            return (null, 0m, false, "This promo code does not apply to your order.");
        }

        return (coupon, discount, waivesShipping, $"Promo code {coupon.Code} applied.");
    }
}
