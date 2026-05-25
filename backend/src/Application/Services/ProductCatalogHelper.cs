using AutoMapper;
using MultiVendorECommerce.Application.DTOs.Products;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

internal static class ProductCatalogHelper
{
    public static async Task<IReadOnlyList<ProductSummaryDto>> MapProductSummariesAsync(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IEnumerable<Guid> productIds,
        CancellationToken cancellationToken)
    {
        var ids = productIds.Distinct().ToList();
        if (ids.Count == 0)
        {
            return [];
        }

        var products = await unitOfWork.Products.FindAsync(
            p => ids.Contains(p.Id) && !p.IsDeleted,
            cancellationToken);

        var images = await unitOfWork.Repository<ProductImage>().FindAsync(
            i => ids.Contains(i.ProductId) && !i.IsDeleted,
            cancellationToken);

        var sellers = await unitOfWork.Sellers.FindAsync(
            s => products.Select(p => p.SellerId).Distinct().Contains(s.Id),
            cancellationToken);

        var sellerLookup = sellers.ToDictionary(s => s.Id, s => s.StoreName);
        var imageLookup = images
            .GroupBy(i => i.ProductId)
            .ToDictionary(
                g => g.Key,
                g => g.OrderByDescending(i => i.IsPrimary).ThenBy(i => i.DisplayOrder)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault());

        return products.Select(p =>
        {
            var dto = mapper.Map<ProductSummaryDto>(p);
            dto.SellerId = p.SellerId;
            dto.SellerName = sellerLookup.GetValueOrDefault(p.SellerId, string.Empty);
            dto.PrimaryImageUrl = imageLookup.GetValueOrDefault(p.Id);
            return dto;
        }).ToList();
    }

    public static async Task EnsureProductExistsAsync(
        IUnitOfWork unitOfWork,
        Guid productId,
        CancellationToken cancellationToken)
    {
        var exists = await unitOfWork.Products.ExistsAsync(productId, cancellationToken);
        if (!exists)
        {
            throw new Exceptions.NotFoundException(nameof(Product), productId);
        }
    }
}
