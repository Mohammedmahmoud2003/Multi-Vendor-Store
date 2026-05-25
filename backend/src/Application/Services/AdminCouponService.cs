using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Coupons;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class AdminCouponService : IAdminCouponService
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminCouponService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PaginatedResult<CouponDto>> GetCouponsAsync(
        PaginationQuery query,
        bool? isActive,
        CancellationToken cancellationToken = default)
    {
        var coupons = await _unitOfWork.Coupons.FindAsync(c => !c.IsDeleted, cancellationToken);
        var ordered = coupons.OrderByDescending(c => c.CreatedAt).AsQueryable();

        if (isActive.HasValue)
        {
            ordered = ordered.Where(c => c.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var term = query.SearchTerm.ToLowerInvariant();
            ordered = ordered.Where(c =>
                c.Code.ToLower().Contains(term) || c.Name.ToLower().Contains(term));
        }

        var totalCount = ordered.Count();
        var page = ordered.Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToList();
        var dtos = await MapCouponsAsync(page, cancellationToken);
        return PaginatedResult<CouponDto>.Create(dtos, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<CouponDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var coupon = await GetCouponOrThrowAsync(id, cancellationToken);
        return (await MapCouponsAsync([coupon], cancellationToken)).First();
    }

    public async Task<CouponDto> CreateAsync(CreateCouponDto dto, CancellationToken cancellationToken = default)
    {
        var code = dto.Code.Trim().ToUpperInvariant();
        var existing = await _unitOfWork.Coupons.FindAsync(c => c.Code.ToUpper() == code && !c.IsDeleted, cancellationToken);
        if (existing.Any())
        {
            throw new BadRequestException($"Coupon code {code} already exists.");
        }

        if (!Enum.TryParse<DiscountType>(dto.DiscountType, true, out var discountType))
        {
            throw new BadRequestException("Invalid discount type.");
        }

        var coupon = new Coupon
        {
            Code = code,
            Name = dto.Name,
            Description = dto.Description,
            DiscountType = discountType,
            DiscountValue = dto.DiscountValue,
            MinimumOrderAmount = dto.MinimumOrderAmount,
            MaximumDiscountAmount = dto.MaximumDiscountAmount,
            UsageLimit = dto.UsageLimit,
            ValidFrom = dto.ValidFrom,
            ValidTo = dto.ValidTo,
            IsActive = dto.IsActive,
            SellerId = dto.SellerId
        };

        await _unitOfWork.Coupons.AddAsync(coupon, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return (await MapCouponsAsync([coupon], cancellationToken)).First();
    }

    public async Task<CouponDto> UpdateAsync(
        Guid id,
        UpdateCouponDto dto,
        CancellationToken cancellationToken = default)
    {
        var coupon = await GetCouponOrThrowAsync(id, cancellationToken);

        if (!Enum.TryParse<DiscountType>(dto.DiscountType, true, out var discountType))
        {
            throw new BadRequestException("Invalid discount type.");
        }

        coupon.Name = dto.Name;
        coupon.Description = dto.Description;
        coupon.DiscountType = discountType;
        coupon.DiscountValue = dto.DiscountValue;
        coupon.MinimumOrderAmount = dto.MinimumOrderAmount;
        coupon.MaximumDiscountAmount = dto.MaximumDiscountAmount;
        coupon.UsageLimit = dto.UsageLimit;
        coupon.ValidFrom = dto.ValidFrom;
        coupon.ValidTo = dto.ValidTo;
        coupon.IsActive = dto.IsActive;
        coupon.SellerId = dto.SellerId;

        await _unitOfWork.Coupons.UpdateAsync(coupon, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return (await MapCouponsAsync([coupon], cancellationToken)).First();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var coupon = await GetCouponOrThrowAsync(id, cancellationToken);
        coupon.IsDeleted = true;
        coupon.DeletedAt = DateTime.UtcNow;
        await _unitOfWork.Coupons.UpdateAsync(coupon, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Coupon> GetCouponOrThrowAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Coupons.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Coupon), id);
    }

    private async Task<List<CouponDto>> MapCouponsAsync(
        IReadOnlyList<Coupon> coupons,
        CancellationToken cancellationToken)
    {
        var sellerIds = coupons.Where(c => c.SellerId.HasValue).Select(c => c.SellerId!.Value).Distinct().ToList();
        var sellers = sellerIds.Count > 0
            ? await _unitOfWork.Sellers.FindAsync(s => sellerIds.Contains(s.Id), cancellationToken)
            : [];
        var sellerLookup = sellers.ToDictionary(s => s.Id, s => s.StoreName);

        return coupons.Select(c => new CouponDto
        {
            Id = c.Id,
            Code = c.Code,
            Name = c.Name,
            Description = c.Description,
            DiscountType = c.DiscountType.ToString(),
            DiscountValue = c.DiscountValue,
            MinimumOrderAmount = c.MinimumOrderAmount,
            MaximumDiscountAmount = c.MaximumDiscountAmount,
            UsageLimit = c.UsageLimit,
            UsedCount = c.UsedCount,
            ValidFrom = c.ValidFrom,
            ValidTo = c.ValidTo,
            IsActive = c.IsActive,
            SellerId = c.SellerId,
            SellerName = c.SellerId.HasValue ? sellerLookup.GetValueOrDefault(c.SellerId.Value) : null
        }).ToList();
    }
}
