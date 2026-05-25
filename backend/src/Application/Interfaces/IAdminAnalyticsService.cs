using MultiVendorECommerce.Application.DTOs.Admin;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IAdminAnalyticsService
{
    Task<AdminAnalyticsOverviewDto> GetOverviewAsync(
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default);
}
