using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.DTOs.Checkout;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Controllers;

public class CheckoutController : ApiControllerBase
{
    private readonly ICheckoutService _checkoutService;

    public CheckoutController(ICheckoutService checkoutService)
    {
        _checkoutService = checkoutService;
    }

    [HttpPost("preview")]
    [Authorize]
    public async Task<IActionResult> PreviewForUser(
        [FromBody] CheckoutPreviewRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _checkoutService.PreviewForUserAsync(User.GetUserId(), request, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost("preview/guest")]
    [AllowAnonymous]
    public async Task<IActionResult> PreviewGuest(
        [FromBody] CheckoutPreviewRequestDto request,
        CancellationToken cancellationToken)
    {
        if (request.Items is null || request.Items.Count == 0)
        {
            return FailResponse("At least one item is required for guest preview.");
        }

        var result = await _checkoutService.PreviewGuestAsync(request, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> PlaceOrder(
        [FromBody] PlaceCheckoutDto request,
        CancellationToken cancellationToken)
    {
        var result = await _checkoutService.PlaceOrderAsync(User.GetUserId(), request, cancellationToken);
        return OkResponse(result, "Order placed successfully.");
    }

    [HttpPost("guest")]
    [AllowAnonymous]
    public async Task<IActionResult> PlaceGuestOrder(
        [FromBody] GuestCheckoutDto request,
        CancellationToken cancellationToken)
    {
        var result = await _checkoutService.PlaceGuestOrderAsync(request, cancellationToken);
        return OkResponse(result, "Order placed successfully.");
    }
}
