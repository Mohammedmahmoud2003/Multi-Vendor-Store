using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.DTOs.Payments;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Controllers;

public class PaymentsController : ApiControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet("config")]
    [AllowAnonymous]
    public IActionResult GetConfig() => OkResponse(_paymentService.GetPublicConfig());

    [HttpGet("my")]
    [Authorize]
    public async Task<IActionResult> GetMyPayments(CancellationToken cancellationToken)
    {
        var result = await _paymentService.GetMyPaymentsAsync(User.GetUserId(), cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _paymentService.GetPaymentByIdAsync(User.GetUserId(), id, cancellationToken);
        return result is null ? NotFound() : OkResponse(result);
    }

    [HttpPost("stripe/payment-intent")]
    [AllowAnonymous]
    public async Task<IActionResult> CreateStripeIntent(
        [FromBody] InitiatePaymentDto request,
        CancellationToken cancellationToken)
    {
        Guid? userId = User.Identity?.IsAuthenticated == true ? User.GetUserId() : null;
        var result = await _paymentService.CreateStripePaymentIntentAsync(userId, request, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost("stripe/checkout-session")]
    [AllowAnonymous]
    public async Task<IActionResult> CreateStripeCheckout(
        [FromBody] InitiatePaymentDto request,
        CancellationToken cancellationToken)
    {
        Guid? userId = User.Identity?.IsAuthenticated == true ? User.GetUserId() : null;
        var result = await _paymentService.CreateStripeCheckoutSessionAsync(userId, request, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost("stripe/confirm")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmStripe(
        [FromBody] ConfirmStripePaymentDto request,
        CancellationToken cancellationToken)
    {
        Guid? userId = User.Identity?.IsAuthenticated == true ? User.GetUserId() : null;
        var result = await _paymentService.ConfirmStripePaymentAsync(userId, request, cancellationToken);
        return OkResponse(result, "Payment confirmed.");
    }

    [HttpPost("paypal/create-order")]
    [AllowAnonymous]
    public async Task<IActionResult> CreatePayPalOrder(
        [FromBody] InitiatePaymentDto request,
        CancellationToken cancellationToken)
    {
        Guid? userId = User.Identity?.IsAuthenticated == true ? User.GetUserId() : null;
        var result = await _paymentService.CreatePayPalOrderAsync(userId, request, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost("paypal/capture")]
    [AllowAnonymous]
    public async Task<IActionResult> CapturePayPal(
        [FromBody] CapturePayPalOrderDto request,
        CancellationToken cancellationToken)
    {
        Guid? userId = User.Identity?.IsAuthenticated == true ? User.GetUserId() : null;
        var result = await _paymentService.CapturePayPalOrderAsync(userId, request, cancellationToken);
        return OkResponse(result, "PayPal payment captured.");
    }

    [HttpPost("{id:guid}/refund")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Refund(
        Guid id,
        [FromBody] RefundPaymentDto request,
        CancellationToken cancellationToken)
    {
        var result = await _paymentService.RefundPaymentAsync(User.GetUserId(), id, request, cancellationToken);
        return OkResponse(result, "Refund processed.");
    }
}
