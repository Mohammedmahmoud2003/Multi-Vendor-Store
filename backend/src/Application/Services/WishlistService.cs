using AutoMapper;
using MultiVendorECommerce.Application.DTOs.Wishlist;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class WishlistService : IWishlistService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public WishlistService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<WishlistItemDto>> GetItemsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.Repository<WishlistItem>()
            .FindAsync(w => w.UserId == userId && !w.IsDeleted, cancellationToken);

        var ordered = items.OrderByDescending(w => w.CreatedAt).ToList();
        var summaries = await ProductCatalogHelper.MapProductSummariesAsync(
            _unitOfWork,
            _mapper,
            ordered.Select(w => w.ProductId),
            cancellationToken);

        var summaryLookup = summaries.ToDictionary(p => p.Id);

        return ordered.Select(w => new WishlistItemDto
        {
            Id = w.Id,
            ProductId = w.ProductId,
            CreatedAt = w.CreatedAt,
            Product = summaryLookup.GetValueOrDefault(w.ProductId)
                ?? throw new NotFoundException(nameof(Product), w.ProductId)
        }).ToList();
    }

    public async Task<WishlistItemDto> AddAsync(
        Guid userId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        await ProductCatalogHelper.EnsureProductExistsAsync(_unitOfWork, productId, cancellationToken);

        var existing = await _unitOfWork.Repository<WishlistItem>()
            .FindAsync(w => w.UserId == userId && w.ProductId == productId && !w.IsDeleted, cancellationToken);

        if (existing.Count > 0)
        {
            return (await GetItemsAsync(userId, cancellationToken))
                .First(i => i.ProductId == productId);
        }

        var item = new WishlistItem { UserId = userId, ProductId = productId };
        await _unitOfWork.Repository<WishlistItem>().AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var summary = (await ProductCatalogHelper.MapProductSummariesAsync(
            _unitOfWork, _mapper, [productId], cancellationToken)).First();

        return new WishlistItemDto
        {
            Id = item.Id,
            ProductId = productId,
            CreatedAt = item.CreatedAt,
            Product = summary
        };
    }

    public async Task RemoveAsync(
        Guid userId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.Repository<WishlistItem>()
            .FindAsync(w => w.UserId == userId && w.ProductId == productId && !w.IsDeleted, cancellationToken);

        var item = items.FirstOrDefault()
            ?? throw new NotFoundException("Wishlist item", productId);

        await _unitOfWork.Repository<WishlistItem>().DeleteAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ContainsAsync(
        Guid userId,
        Guid productId,
        CancellationToken cancellationToken = default) =>
        await _unitOfWork.Repository<WishlistItem>()
            .CountAsync(w => w.UserId == userId && w.ProductId == productId && !w.IsDeleted, cancellationToken) > 0;
}
