using FluentValidation;
using MultiVendorECommerce.Application.DTOs.Orders;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Application.Validators.Orders;

public class UpdateOrderStatusValidator : AbstractValidator<UpdateOrderStatusDto>
{
    private static readonly string[] AllowedStatuses =
    [
        nameof(OrderStatus.Pending),
        nameof(OrderStatus.Processing),
        nameof(OrderStatus.Shipped),
        nameof(OrderStatus.Delivered),
        nameof(OrderStatus.Cancelled),
        nameof(OrderStatus.Confirmed)
    ];

    public UpdateOrderStatusValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty()
            .Must(s => AllowedStatuses.Contains(s, StringComparer.OrdinalIgnoreCase))
            .WithMessage($"Status must be one of: {string.Join(", ", AllowedStatuses)}");
    }
}
