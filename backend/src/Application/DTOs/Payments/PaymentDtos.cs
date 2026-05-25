namespace MultiVendorECommerce.Application.DTOs.Payments;

public class PaymentConfigDto
{
    public bool UseMockPayments { get; set; }
    public string Currency { get; set; } = "usd";
    public string? StripePublishableKey { get; set; }
    public string? PayPalClientId { get; set; }
    public bool StripeEnabled { get; set; }
    public bool PayPalEnabled { get; set; }
}

public class PaymentDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public Guid CheckoutGroupId { get; set; }
    public string PaymentReference { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal RefundedAmount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? TransactionId { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime? RefundedAt { get; set; }
    public string? FailureReason { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class InitiatePaymentDto
{
    public Guid CheckoutGroupId { get; set; }
    public string Provider { get; set; } = "Stripe";
    public string? CustomerEmail { get; set; }
}

public class StripePaymentIntentResponseDto
{
    public string PaymentIntentId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public bool IsMock { get; set; }
}

public class StripeCheckoutSessionResponseDto
{
    public string SessionId { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public bool IsMock { get; set; }
}

public class ConfirmStripePaymentDto
{
    public Guid CheckoutGroupId { get; set; }
    public string PaymentIntentId { get; set; } = string.Empty;
}

public class PayPalOrderResponseDto
{
    public string PayPalOrderId { get; set; } = string.Empty;
    public string? ApprovalUrl { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public bool IsMock { get; set; }
}

public class CapturePayPalOrderDto
{
    public Guid CheckoutGroupId { get; set; }
    public string PayPalOrderId { get; set; } = string.Empty;
}

public class PaymentConfirmationResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public IReadOnlyList<Guid> OrderIds { get; set; } = [];
    public decimal GrandTotal { get; set; }
}

public class RefundPaymentDto
{
    public decimal? Amount { get; set; }
    public string? Reason { get; set; }
}

public class RefundResultDto
{
    public Guid PaymentId { get; set; }
    public decimal RefundedAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? RefundTransactionId { get; set; }
    public string Message { get; set; } = string.Empty;
}
