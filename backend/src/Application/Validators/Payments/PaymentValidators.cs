using FluentValidation;
using MultiVendorECommerce.Application.DTOs.Payments;

namespace MultiVendorECommerce.Application.Validators.Payments;

public class InitiatePaymentValidator : AbstractValidator<InitiatePaymentDto>
{
    public InitiatePaymentValidator()
    {
        RuleFor(x => x.CheckoutGroupId).NotEmpty();
        RuleFor(x => x.Provider).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CustomerEmail).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.CustomerEmail));
    }
}

public class ConfirmStripePaymentValidator : AbstractValidator<ConfirmStripePaymentDto>
{
    public ConfirmStripePaymentValidator()
    {
        RuleFor(x => x.CheckoutGroupId).NotEmpty();
        RuleFor(x => x.PaymentIntentId).NotEmpty().MaximumLength(200);
    }
}

public class CapturePayPalOrderValidator : AbstractValidator<CapturePayPalOrderDto>
{
    public CapturePayPalOrderValidator()
    {
        RuleFor(x => x.CheckoutGroupId).NotEmpty();
        RuleFor(x => x.PayPalOrderId).NotEmpty().MaximumLength(200);
    }
}

public class RefundPaymentValidator : AbstractValidator<RefundPaymentDto>
{
    public RefundPaymentValidator()
    {
        RuleFor(x => x.Amount).GreaterThan(0).When(x => x.Amount.HasValue);
        RuleFor(x => x.Reason).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Reason));
    }
}
