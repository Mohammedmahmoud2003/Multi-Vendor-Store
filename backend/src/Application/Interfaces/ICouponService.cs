using MultiVendorECommerce.Application.DTOs.Coupons;
using MultiVendorECommerce.Domain.Entities;

namespace MultiVendorECommerce.Application.Interfaces;

public interface ICouponService
{
    Task<CouponValidationResultDto> ValidateAsync(ValidateCouponDto request, CancellationToken cancellationToken = default);
    Task<(Coupon? Coupon, decimal DiscountAmount, bool WaivesShipping, string Message)> ResolveCouponAsync(
        string? couponCode,
        decimal subTotal,
        CancellationToken cancellationToken = default);
}
