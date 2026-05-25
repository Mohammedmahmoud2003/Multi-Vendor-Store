using MultiVendorECommerce.Application.DTOs.Banners;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IBannerService
{
    Task<IReadOnlyList<BannerDto>> GetActiveBannersAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BannerDto>> GetAllBannersAsync(CancellationToken cancellationToken = default);

    Task<BannerDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<BannerDto> CreateAsync(CreateBannerDto dto, CancellationToken cancellationToken = default);

    Task<BannerDto> UpdateAsync(Guid id, UpdateBannerDto dto, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
