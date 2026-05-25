using MultiVendorECommerce.Application.DTOs.Cart;

namespace MultiVendorECommerce.Application.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<CartItemDto> AddItemAsync(Guid userId, AddToCartItemDto request, CancellationToken cancellationToken = default);
    Task<CartItemDto> UpdateQuantityAsync(Guid userId, Guid productId, UpdateCartItemQuantityDto request, CancellationToken cancellationToken = default);
    Task RemoveItemAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
    Task ClearAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<CartDto> MergeGuestCartAsync(Guid userId, MergeGuestCartDto request, CancellationToken cancellationToken = default);
    Task<int> GetItemCountAsync(Guid userId, CancellationToken cancellationToken = default);
}
