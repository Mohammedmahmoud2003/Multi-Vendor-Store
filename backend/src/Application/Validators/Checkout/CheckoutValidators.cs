using FluentValidation;
using MultiVendorECommerce.Application.DTOs.Checkout;
using MultiVendorECommerce.Application.DTOs.Coupons;

namespace MultiVendorECommerce.Application.Validators.Checkout;

public class CheckoutPreviewRequestValidator : AbstractValidator<CheckoutPreviewRequestDto>
{
    public CheckoutPreviewRequestValidator()
    {
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.Quantity).GreaterThan(0).LessThanOrEqualTo(99);
        }).When(x => x.Items is not null && x.Items.Count > 0);
    }
}

public class PlaceCheckoutValidator : AbstractValidator<PlaceCheckoutDto>
{
    public PlaceCheckoutValidator()
    {
        RuleFor(x => x)
            .Must(x => x.ShippingAddressId.HasValue || HasInlineAddress(x.ShippingAddress))
            .WithMessage("A shipping address is required.");

        RuleFor(x => x.ShippingAddress!)
            .SetValidator(new CheckoutShippingAddressValidator()!)
            .When(x => x.ShippingAddress is not null && !x.ShippingAddressId.HasValue);

        RuleFor(x => x.PaymentMethod).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Notes).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Notes));
        RuleFor(x => x.CouponCode).MaximumLength(50).When(x => !string.IsNullOrWhiteSpace(x.CouponCode));
    }

    private static bool HasInlineAddress(CheckoutShippingAddressDto? address) =>
        address is not null && !string.IsNullOrWhiteSpace(address.Street);
}

public class GuestCheckoutValidator : AbstractValidator<GuestCheckoutDto>
{
    public GuestCheckoutValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.ShippingAddress).SetValidator(new CheckoutShippingAddressValidator());
        RuleFor(x => x.Items).NotEmpty();
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.Quantity).GreaterThan(0).LessThanOrEqualTo(99);
        });
        RuleFor(x => x.PaymentMethod).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Notes).MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Notes));
    }
}

public class CheckoutShippingAddressValidator : AbstractValidator<CheckoutShippingAddressDto>
{
    public CheckoutShippingAddressValidator()
    {
        RuleFor(x => x.Street).NotEmpty().MaximumLength(200);
        RuleFor(x => x.City).NotEmpty().MaximumLength(100);
        RuleFor(x => x.State).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Country).NotEmpty().MaximumLength(100);
        RuleFor(x => x.PostalCode).NotEmpty().MaximumLength(20);
        RuleFor(x => x.PhoneNumber).MaximumLength(30).When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber));
    }
}

public class ValidateCouponValidator : AbstractValidator<ValidateCouponDto>
{
    public ValidateCouponValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.SubTotal).GreaterThanOrEqualTo(0);
    }
}
