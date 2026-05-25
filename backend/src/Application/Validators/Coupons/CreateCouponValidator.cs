using FluentValidation;
using MultiVendorECommerce.Application.DTOs.Coupons;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Application.Validators.Coupons;

public class CreateCouponValidator : AbstractValidator<CreateCouponDto>
{
    public CreateCouponValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.DiscountType)
            .Must(t => Enum.TryParse<DiscountType>(t, true, out _))
            .WithMessage("Discount type must be Percentage or FixedAmount.");
        RuleFor(x => x.DiscountValue).GreaterThan(0);
        RuleFor(x => x.ValidTo).GreaterThan(x => x.ValidFrom);
    }
}
