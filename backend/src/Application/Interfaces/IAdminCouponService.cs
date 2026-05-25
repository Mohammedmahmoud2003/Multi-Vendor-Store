using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Coupons;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IAdminCouponService
{
    Task<PaginatedResult<CouponDto>> GetCouponsAsync(
        PaginationQuery query,
        bool? isActive,
        CancellationToken cancellationToken = default);

    Task<CouponDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<CouponDto> CreateAsync(CreateCouponDto dto, CancellationToken cancellationToken = default);

    Task<CouponDto> UpdateAsync(Guid id, UpdateCouponDto dto, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
