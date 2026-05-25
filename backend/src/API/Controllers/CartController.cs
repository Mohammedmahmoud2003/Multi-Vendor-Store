using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.DTOs.Cart;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Controllers;

[Authorize]
public class CartController : ApiControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(CancellationToken cancellationToken)
    {
        var result = await _cartService.GetCartAsync(User.GetUserId(), cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("count")]
    public async Task<IActionResult> GetCount(CancellationToken cancellationToken)
    {
        var count = await _cartService.GetItemCountAsync(User.GetUserId(), cancellationToken);
        return OkResponse(new { count });
    }

    [HttpPost("items")]
    public async Task<IActionResult> AddItem([FromBody] AddToCartItemDto request, CancellationToken cancellationToken)
    {
        var result = await _cartService.AddItemAsync(User.GetUserId(), request, cancellationToken);
        return OkResponse(result, "Item added to cart.");
    }

    [HttpPut("items/{productId:guid}")]
    public async Task<IActionResult> UpdateQuantity(
        Guid productId,
        [FromBody] UpdateCartItemQuantityDto request,
        CancellationToken cancellationToken)
    {
        var result = await _cartService.UpdateQuantityAsync(User.GetUserId(), productId, request, cancellationToken);
        return OkResponse(result, "Cart updated.");
    }

    [HttpDelete("items/{productId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid productId, CancellationToken cancellationToken)
    {
        await _cartService.RemoveItemAsync(User.GetUserId(), productId, cancellationToken);
        return OkResponse<object?>(null, "Item removed from cart.");
    }

    [HttpDelete("clear")]
    public async Task<IActionResult> Clear(CancellationToken cancellationToken)
    {
        await _cartService.ClearAsync(User.GetUserId(), cancellationToken);
        return OkResponse<object?>(null, "Cart cleared.");
    }

    [HttpPost("merge")]
    public async Task<IActionResult> MergeGuestCart(
        [FromBody] MergeGuestCartDto request,
        CancellationToken cancellationToken)
    {
        var result = await _cartService.MergeGuestCartAsync(User.GetUserId(), request, cancellationToken);
        return OkResponse(result, "Guest cart merged.");
    }
}
