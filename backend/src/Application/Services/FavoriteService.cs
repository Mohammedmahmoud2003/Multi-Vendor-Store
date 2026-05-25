using AutoMapper;
using MultiVendorECommerce.Application.DTOs.Favorites;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class FavoriteService : IFavoriteService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public FavoriteService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<FavoriteItemDto>> GetItemsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var items = await _unitOfWork.Repository<FavoriteItem>()
            .FindAsync(f => f.UserId == userId && !f.IsDeleted, cancellationToken);

        var ordered = items.OrderByDescending(f => f.CreatedAt).ToList();
        var summaries = await ProductCatalogHelper.MapProductSummariesAsync(
            _unitOfWork,
            _mapper,
            ordered.Select(f => f.ProductId),
            cancellationToken);

        var summaryLookup = summaries.ToDictionary(p => p.Id);

        return ordered.Select(f => new FavoriteItemDto
        {
            Id = f.Id,
            ProductId = f.ProductId,
            CreatedAt = f.CreatedAt,
            Product = summaryLookup.GetValueOrDefault(f.ProductId)
                ?? throw new NotFoundException(nameof(Product), f.ProductId)
        }).ToList();
    }

    public async Task<FavoriteItemDto> AddAsync(
        Guid userId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        await ProductCatalogHelper.EnsureProductExistsAsync(_unitOfWork, productId, cancellationToken);

        var existing = await _unitOfWork.Repository<FavoriteItem>()
            .FindAsync(f => f.UserId == userId && f.ProductId == productId && !f.IsDeleted, cancellationToken);

        if (existing.Count > 0)
        {
            return (await GetItemsAsync(userId, cancellationToken))
                .First(i => i.ProductId == productId);
        }

        var item = new FavoriteItem { UserId = userId, ProductId = productId };
        await _unitOfWork.Repository<FavoriteItem>().AddAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var summary = (await ProductCatalogHelper.MapProductSummariesAsync(
            _unitOfWork, _mapper, [productId], cancellationToken)).First();

        return new FavoriteItemDto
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
        var items = await _unitOfWork.Repository<FavoriteItem>()
            .FindAsync(f => f.UserId == userId && f.ProductId == productId && !f.IsDeleted, cancellationToken);

        var item = items.FirstOrDefault()
            ?? throw new NotFoundException("Favorite item", productId);

        await _unitOfWork.Repository<FavoriteItem>().DeleteAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ContainsAsync(
        Guid userId,
        Guid productId,
        CancellationToken cancellationToken = default) =>
        await _unitOfWork.Repository<FavoriteItem>()
            .CountAsync(f => f.UserId == userId && f.ProductId == productId && !f.IsDeleted, cancellationToken) > 0;
}
