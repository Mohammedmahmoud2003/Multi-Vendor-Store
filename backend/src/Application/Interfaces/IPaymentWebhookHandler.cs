using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IPaymentWebhookHandler
{
    Task OnPaymentSucceededAsync(
        Guid checkoutGroupId,
        string transactionId,
        PaymentMethod method,
        CancellationToken cancellationToken = default);

    Task OnPaymentFailedAsync(
        Guid checkoutGroupId,
        string reason,
        CancellationToken cancellationToken = default);
}
