using FluentValidation;
using MultiVendorECommerce.Application.DTOs.Products;

namespace MultiVendorECommerce.Application.Validators.Products;

public class UpdateInventoryValidator : AbstractValidator<UpdateInventoryDto>
{
    public UpdateInventoryValidator()
    {
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
        RuleFor(x => x.LowStockThreshold).GreaterThanOrEqualTo(0);
    }
}
