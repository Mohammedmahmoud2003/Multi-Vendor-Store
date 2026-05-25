using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Sellers;

namespace MultiVendorECommerce.Application.Interfaces;

public interface ISellerPortalService
{
    Task<SellerDashboardDto> GetDashboardAsync(
        Guid userId,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default);

    Task<SellerEarningsDto> GetEarningsAsync(
        Guid userId,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default);

    Task<SellerReportsDto> GetReportsAsync(
        Guid userId,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default);

    Task<PaginatedResult<SellerPayoutSummaryDto>> GetPayoutsAsync(
        Guid userId,
        PaginationQuery query,
        string? status,
        CancellationToken cancellationToken = default);

    Task<SellerPayoutRequestResultDto> RequestPayoutAsync(
        Guid userId,
        CreateSellerPayoutRequestDto request,
        CancellationToken cancellationToken = default);
}

