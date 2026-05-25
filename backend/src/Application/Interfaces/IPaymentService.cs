using MultiVendorECommerce.Application.DTOs.Payments;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IPaymentService
{
    PaymentConfigDto GetPublicConfig();
    Task<IReadOnlyList<PaymentDto>> GetMyPaymentsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<PaymentDto?> GetPaymentByIdAsync(Guid userId, Guid paymentId, CancellationToken cancellationToken = default);
    Task<StripePaymentIntentResponseDto> CreateStripePaymentIntentAsync(
        Guid? userId,
        InitiatePaymentDto request,
        CancellationToken cancellationToken = default);
    Task<StripeCheckoutSessionResponseDto> CreateStripeCheckoutSessionAsync(
        Guid? userId,
        InitiatePaymentDto request,
        CancellationToken cancellationToken = default);
    Task<PaymentConfirmationResultDto> ConfirmStripePaymentAsync(
        Guid? userId,
        ConfirmStripePaymentDto request,
        CancellationToken cancellationToken = default);
    Task<PayPalOrderResponseDto> CreatePayPalOrderAsync(
        Guid? userId,
        InitiatePaymentDto request,
        CancellationToken cancellationToken = default);
    Task<PaymentConfirmationResultDto> CapturePayPalOrderAsync(
        Guid? userId,
        CapturePayPalOrderDto request,
        CancellationToken cancellationToken = default);
    Task<RefundResultDto> RefundPaymentAsync(
        Guid adminUserId,
        Guid paymentId,
        RefundPaymentDto request,
        CancellationToken cancellationToken = default);
    Task HandleStripeWebhookAsync(string json, string signatureHeader, CancellationToken cancellationToken = default);
    Task HandlePayPalWebhookAsync(string json, CancellationToken cancellationToken = default);
}
