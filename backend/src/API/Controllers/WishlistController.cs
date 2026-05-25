using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Controllers;

[Authorize]
public class WishlistController : ApiControllerBase
{
    private readonly IWishlistService _wishlistService;

    public WishlistController(IWishlistService wishlistService)
    {
        _wishlistService = wishlistService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _wishlistService.GetItemsAsync(User.GetUserId(), cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{productId:guid}/exists")]
    public async Task<IActionResult> Exists(Guid productId, CancellationToken cancellationToken)
    {
        var exists = await _wishlistService.ContainsAsync(User.GetUserId(), productId, cancellationToken);
        return OkResponse(new { exists });
    }

    [HttpPost("{productId:guid}")]
    public async Task<IActionResult> Add(Guid productId, CancellationToken cancellationToken)
    {
        var result = await _wishlistService.AddAsync(User.GetUserId(), productId, cancellationToken);
        return OkResponse(result, "Added to wishlist.");
    }

    [HttpDelete("{productId:guid}")]
    public async Task<IActionResult> Remove(Guid productId, CancellationToken cancellationToken)
    {
        await _wishlistService.RemoveAsync(User.GetUserId(), productId, cancellationToken);
        return OkResponse<object?>(null, "Removed from wishlist.");
    }
}
