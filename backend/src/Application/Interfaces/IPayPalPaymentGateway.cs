using MultiVendorECommerce.Application.DTOs.Payments;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IPayPalPaymentGateway
{
    bool IsConfigured { get; }
    Task<PayPalOrderResponseDto> CreateOrderAsync(
        decimal amount,
        string currency,
        Guid checkoutGroupId,
        IReadOnlyList<Guid> orderIds,
        string returnUrl,
        string cancelUrl,
        CancellationToken cancellationToken = default);
    Task<bool> CaptureOrderAsync(string payPalOrderId, CancellationToken cancellationToken = default);
    Task<string> RefundCaptureAsync(string captureId, decimal? amount, string currency, CancellationToken cancellationToken = default);
    Task ProcessWebhookAsync(string json, CancellationToken cancellationToken = default);
}
