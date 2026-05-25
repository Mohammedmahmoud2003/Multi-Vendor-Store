using MultiVendorECommerce.Application.DTOs.Wishlist;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IWishlistService
{
    Task<IReadOnlyList<WishlistItemDto>> GetItemsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<WishlistItemDto> AddAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
    Task<bool> ContainsAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
}
