using FluentValidation;
using MultiVendorECommerce.Application.DTOs.Cart;

namespace MultiVendorECommerce.Application.Validators.Cart;

public class AddToCartItemValidator : AbstractValidator<AddToCartItemDto>
{
    public AddToCartItemValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(99);
    }
}

public class UpdateCartItemQuantityValidator : AbstractValidator<UpdateCartItemQuantityDto>
{
    public UpdateCartItemQuantityValidator()
    {
        RuleFor(x => x.Quantity).GreaterThan(0).LessThanOrEqualTo(99);
    }
}

public class MergeGuestCartValidator : AbstractValidator<MergeGuestCartDto>
{
    public MergeGuestCartValidator()
    {
        RuleForEach(x => x.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.ProductId).NotEmpty();
            item.RuleFor(i => i.Quantity).GreaterThan(0).LessThanOrEqualTo(99);
        });
    }
}
