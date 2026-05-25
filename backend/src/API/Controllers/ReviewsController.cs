using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.DTOs.Reviews;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Controllers;

public class ReviewsController : ApiControllerBase
{
    private readonly IReviewService _reviewService;

    public ReviewsController(IReviewService reviewService)
    {
        _reviewService = reviewService;
    }

    [HttpGet("product/{productId:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetByProduct(Guid productId, CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetByProductIdAsync(productId, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("my")]
    [Authorize]
    public async Task<IActionResult> GetMyReviews(CancellationToken cancellationToken)
    {
        var result = await _reviewService.GetMyReviewsAsync(User.GetUserId(), cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateReviewDto dto, CancellationToken cancellationToken)
    {
        var result = await _reviewService.CreateAsync(User.GetUserId(), dto, cancellationToken);
        return OkResponse(result, "Review submitted successfully.");
    }

    [HttpPut("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateReviewDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _reviewService.UpdateAsync(User.GetUserId(), id, dto, cancellationToken);
        return OkResponse(result, "Review updated successfully.");
    }

    [HttpDelete("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _reviewService.DeleteAsync(User.GetUserId(), id, cancellationToken);
        return OkResponse<object?>(null, "Review deleted successfully.");
    }
}
