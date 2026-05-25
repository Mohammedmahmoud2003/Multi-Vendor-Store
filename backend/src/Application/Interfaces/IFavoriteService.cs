using MultiVendorECommerce.Application.DTOs.Favorites;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IFavoriteService
{
    Task<IReadOnlyList<FavoriteItemDto>> GetItemsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<FavoriteItemDto> AddAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
    Task RemoveAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
    Task<bool> ContainsAsync(Guid userId, Guid productId, CancellationToken cancellationToken = default);
}
