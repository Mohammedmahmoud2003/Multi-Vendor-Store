using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Domain.Entities;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IProductRepository
{
    Task<(IReadOnlyList<Product> Items, int TotalCount)> SearchAsync(
        ProductFilterQuery filter,
        bool includeInactive,
        CancellationToken cancellationToken = default);

    Task<Product?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
}
