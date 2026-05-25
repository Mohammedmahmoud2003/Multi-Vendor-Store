using MultiVendorECommerce.Application.DTOs.Reviews;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IReviewService
{
    Task<IReadOnlyList<ReviewDto>> GetByProductIdAsync(Guid productId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReviewDto>> GetMyReviewsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ReviewDto> CreateAsync(Guid userId, CreateReviewDto dto, CancellationToken cancellationToken = default);
    Task<ReviewDto> UpdateAsync(Guid userId, Guid reviewId, UpdateReviewDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, Guid reviewId, CancellationToken cancellationToken = default);
}
