using FluentValidation;
using MultiVendorECommerce.Application.DTOs.Products;

namespace MultiVendorECommerce.Application.Validators.Products;

public class ProductSpecificationInputValidator : AbstractValidator<ProductSpecificationInputDto>
{
    public ProductSpecificationInputValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Value).NotEmpty().MaximumLength(500);
        RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0);
    }
}
