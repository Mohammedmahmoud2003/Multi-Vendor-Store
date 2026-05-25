using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Products;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IProductService
{
    Task<PaginatedResult<ProductDto>> SearchAsync(ProductFilterQuery query, CancellationToken cancellationToken = default);
    Task<ProductDetailDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<ProductDetailDto> GetDetailForManagementAsync(Guid userId, Guid id, bool isAdmin, CancellationToken cancellationToken = default);
    Task<PaginatedResult<ProductDto>> GetMyProductsAsync(Guid userId, ProductFilterQuery query, CancellationToken cancellationToken = default);
    Task<PaginatedResult<ProductDto>> GetAllForAdminAsync(ProductFilterQuery query, CancellationToken cancellationToken = default);
    Task<ProductDetailDto> CreateAsync(Guid userId, CreateProductDto dto, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ProductDetailDto> UpdateAsync(Guid userId, Guid productId, UpdateProductDto dto, bool isAdmin, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, Guid productId, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ProductDetailDto> UpdateInventoryAsync(Guid userId, Guid productId, UpdateInventoryDto dto, bool isAdmin, CancellationToken cancellationToken = default);
    Task<ProductImageDto> AddImageAsync(Guid userId, Guid productId, string imageUrl, string? altText, bool isPrimary, bool isAdmin, CancellationToken cancellationToken = default);
    Task DeleteImageAsync(Guid userId, Guid imageId, bool isAdmin, CancellationToken cancellationToken = default);
}
