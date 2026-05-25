using MultiVendorECommerce.Application.DTOs.Products;

namespace MultiVendorECommerce.Application.DTOs.Favorites;

public class FavoriteItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public DateTime CreatedAt { get; set; }
    public ProductSummaryDto Product { get; set; } = null!;
}
