using MultiVendorECommerce.Application.DTOs.Banners;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class BannerService : IBannerService
{
    private readonly IUnitOfWork _unitOfWork;

    public BannerService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<BannerDto>> GetActiveBannersAsync(
        CancellationToken cancellationToken = default)
    {
        var now = DateTime.UtcNow;
        var banners = await _unitOfWork.Repository<Banner>()
            .FindAsync(b => !b.IsDeleted && b.IsActive, cancellationToken);

        return banners
            .Where(b => (!b.ValidFrom.HasValue || b.ValidFrom <= now) &&
                        (!b.ValidTo.HasValue || b.ValidTo >= now))
            .OrderBy(b => b.DisplayOrder)
            .Select(Map)
            .ToList();
    }

    public async Task<IReadOnlyList<BannerDto>> GetAllBannersAsync(
        CancellationToken cancellationToken = default)
    {
        var banners = await _unitOfWork.Repository<Banner>()
            .FindAsync(b => !b.IsDeleted, cancellationToken);

        return banners.OrderBy(b => b.DisplayOrder).Select(Map).ToList();
    }

    public async Task<BannerDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var banner = await GetBannerOrThrowAsync(id, cancellationToken);
        return Map(banner);
    }

    public async Task<BannerDto> CreateAsync(CreateBannerDto dto, CancellationToken cancellationToken = default)
    {
        var banner = new Banner
        {
            Title = dto.Title,
            Subtitle = dto.Subtitle,
            ImageUrl = dto.ImageUrl,
            LinkUrl = dto.LinkUrl,
            ButtonText = dto.ButtonText,
            DisplayOrder = dto.DisplayOrder,
            IsActive = dto.IsActive,
            ValidFrom = dto.ValidFrom,
            ValidTo = dto.ValidTo
        };

        await _unitOfWork.Repository<Banner>().AddAsync(banner, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(banner);
    }

    public async Task<BannerDto> UpdateAsync(
        Guid id,
        UpdateBannerDto dto,
        CancellationToken cancellationToken = default)
    {
        var banner = await GetBannerOrThrowAsync(id, cancellationToken);
        banner.Title = dto.Title;
        banner.Subtitle = dto.Subtitle;
        banner.ImageUrl = dto.ImageUrl;
        banner.LinkUrl = dto.LinkUrl;
        banner.ButtonText = dto.ButtonText;
        banner.DisplayOrder = dto.DisplayOrder;
        banner.IsActive = dto.IsActive;
        banner.ValidFrom = dto.ValidFrom;
        banner.ValidTo = dto.ValidTo;

        await _unitOfWork.Repository<Banner>().UpdateAsync(banner, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Map(banner);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var banner = await GetBannerOrThrowAsync(id, cancellationToken);
        banner.IsDeleted = true;
        banner.DeletedAt = DateTime.UtcNow;
        await _unitOfWork.Repository<Banner>().UpdateAsync(banner, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Banner> GetBannerOrThrowAsync(Guid id, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Repository<Banner>().GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Banner), id);
    }

    private static BannerDto Map(Banner b) => new()
    {
        Id = b.Id,
        Title = b.Title,
        Subtitle = b.Subtitle,
        ImageUrl = b.ImageUrl,
        LinkUrl = b.LinkUrl,
        ButtonText = b.ButtonText,
        DisplayOrder = b.DisplayOrder,
        IsActive = b.IsActive,
        ValidFrom = b.ValidFrom,
        ValidTo = b.ValidTo
    };
}
