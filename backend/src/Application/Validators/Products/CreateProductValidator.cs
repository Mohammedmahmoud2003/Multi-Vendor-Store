using FluentValidation;
using MultiVendorECommerce.Application.DTOs.Products;

namespace MultiVendorECommerce.Application.Validators.Products;

public class CreateProductValidator : AbstractValidator<CreateProductDto>
{
    public CreateProductValidator()
    {
        RuleFor(x => x.CategoryId).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
        RuleFor(x => x.LowStockThreshold).GreaterThanOrEqualTo(0);
        RuleFor(x => x.ShortDescription).MaximumLength(500).When(x => !string.IsNullOrEmpty(x.ShortDescription));
        RuleForEach(x => x.Specifications).SetValidator(new ProductSpecificationInputValidator());
    }
}
