using AutoMapper;
using MultiVendorECommerce.Application.DTOs.Reviews;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class ReviewService : IReviewService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ReviewService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ReviewDto>> GetByProductIdAsync(
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        var reviews = await _unitOfWork.Reviews.FindAsync(
            r => r.ProductId == productId && r.IsApproved && !r.IsDeleted,
            cancellationToken);

        return await MapReviewsAsync(reviews.OrderByDescending(r => r.CreatedAt).ToList(), cancellationToken);
    }

    public async Task<IReadOnlyList<ReviewDto>> GetMyReviewsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var reviews = await _unitOfWork.Reviews.FindAsync(
            r => r.UserId == userId && !r.IsDeleted,
            cancellationToken);

        return await MapReviewsAsync(reviews.OrderByDescending(r => r.CreatedAt).ToList(), cancellationToken);
    }

    public async Task<ReviewDto> CreateAsync(
        Guid userId,
        CreateReviewDto dto,
        CancellationToken cancellationToken = default)
    {
        await ProductCatalogHelper.EnsureProductExistsAsync(_unitOfWork, dto.ProductId, cancellationToken);

        var existing = await _unitOfWork.Reviews.FindAsync(
            r => r.UserId == userId && r.ProductId == dto.ProductId && !r.IsDeleted,
            cancellationToken);

        if (existing.Count > 0)
        {
            throw new BadRequestException("You have already reviewed this product.");
        }

        var review = new Review
        {
            ProductId = dto.ProductId,
            UserId = userId,
            OrderId = dto.OrderId,
            Rating = dto.Rating,
            Title = dto.Title?.Trim(),
            Comment = dto.Comment.Trim(),
            IsApproved = true,
            IsVerifiedPurchase = dto.OrderId.HasValue
        };

        await _unitOfWork.Reviews.AddAsync(review, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await UpdateProductRatingAsync(dto.ProductId, cancellationToken);

        var mapped = (await MapReviewsAsync([review], cancellationToken)).First();
        return mapped;
    }

    public async Task<ReviewDto> UpdateAsync(
        Guid userId,
        Guid reviewId,
        UpdateReviewDto dto,
        CancellationToken cancellationToken = default)
    {
        var review = await GetOwnedReviewAsync(userId, reviewId, cancellationToken);

        review.Rating = dto.Rating;
        review.Title = dto.Title?.Trim();
        review.Comment = dto.Comment.Trim();

        await _unitOfWork.Reviews.UpdateAsync(review, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await UpdateProductRatingAsync(review.ProductId, cancellationToken);

        return (await MapReviewsAsync([review], cancellationToken)).First();
    }

    public async Task DeleteAsync(
        Guid userId,
        Guid reviewId,
        CancellationToken cancellationToken = default)
    {
        var review = await GetOwnedReviewAsync(userId, reviewId, cancellationToken);
        var productId = review.ProductId;

        await _unitOfWork.Reviews.DeleteAsync(review, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await UpdateProductRatingAsync(productId, cancellationToken);
    }

    private async Task<Review> GetOwnedReviewAsync(
        Guid userId,
        Guid reviewId,
        CancellationToken cancellationToken)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(reviewId, cancellationToken)
            ?? throw new NotFoundException(nameof(Review), reviewId);

        if (review.UserId != userId)
        {
            throw new NotFoundException(nameof(Review), reviewId);
        }

        return review;
    }

    private async Task<IReadOnlyList<ReviewDto>> MapReviewsAsync(
        IReadOnlyList<Review> reviews,
        CancellationToken cancellationToken)
    {
        if (reviews.Count == 0)
        {
            return [];
        }

        var productIds = reviews.Select(r => r.ProductId).Distinct().ToList();
        var products = await _unitOfWork.Products.FindAsync(
            p => productIds.Contains(p.Id),
            cancellationToken);
        var productLookup = products.ToDictionary(p => p.Id, p => p.Name);

        return reviews.Select(r => new ReviewDto
        {
            Id = r.Id,
            ProductId = r.ProductId,
            ProductName = productLookup.GetValueOrDefault(r.ProductId, string.Empty),
            Rating = r.Rating,
            Title = r.Title,
            Comment = r.Comment,
            IsApproved = r.IsApproved,
            IsVerifiedPurchase = r.IsVerifiedPurchase,
            ReviewerName = "Customer",
            CreatedAt = r.CreatedAt
        }).ToList();
    }

    private async Task UpdateProductRatingAsync(Guid productId, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId, cancellationToken);
        if (product is null)
        {
            return;
        }

        var reviews = await _unitOfWork.Reviews.FindAsync(
            r => r.ProductId == productId && r.IsApproved && !r.IsDeleted,
            cancellationToken);

        product.ReviewCount = reviews.Count;
        product.AverageRating = reviews.Count == 0
            ? 0
            : reviews.Average(r => r.Rating);

        await _unitOfWork.Products.UpdateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
