using MultiVendorECommerce.Application.DTOs.Payments;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IStripePaymentGateway
{
    bool IsConfigured { get; }
    Task<StripePaymentIntentResponseDto> CreatePaymentIntentAsync(
        decimal amount,
        string currency,
        Guid checkoutGroupId,
        IReadOnlyList<Guid> orderIds,
        string? customerEmail,
        CancellationToken cancellationToken = default);
    Task<StripeCheckoutSessionResponseDto> CreateCheckoutSessionAsync(
        decimal amount,
        string currency,
        Guid checkoutGroupId,
        IReadOnlyList<Guid> orderIds,
        string successUrl,
        string cancelUrl,
        string? customerEmail,
        CancellationToken cancellationToken = default);
    Task<bool> VerifyAndGetPaymentIntentStatusAsync(
        string paymentIntentId,
        CancellationToken cancellationToken = default);
    Task<string> RefundAsync(
        string paymentIntentId,
        decimal? amount,
        CancellationToken cancellationToken = default);
    Task ProcessWebhookAsync(string json, string signature, CancellationToken cancellationToken = default);
}
