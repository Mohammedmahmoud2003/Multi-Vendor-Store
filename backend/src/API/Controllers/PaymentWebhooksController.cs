using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Controllers;

[ApiController]
[Route("api/webhooks/payments")]
public class PaymentWebhooksController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentWebhooksController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("stripe")]
    public async Task<IActionResult> StripeWebhook(CancellationToken cancellationToken)
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync(cancellationToken);
        var signature = Request.Headers["Stripe-Signature"].ToString();
        await _paymentService.HandleStripeWebhookAsync(json, signature, cancellationToken);
        return Ok();
    }

    [HttpPost("paypal")]
    public async Task<IActionResult> PayPalWebhook(CancellationToken cancellationToken)
    {
        var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync(cancellationToken);
        await _paymentService.HandlePayPalWebhookAsync(json, cancellationToken);
        return Ok();
    }
}
