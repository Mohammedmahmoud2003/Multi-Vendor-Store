using FluentValidation;
using MultiVendorECommerce.Application.DTOs.Auth;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Application.Validators.Auth;

public class RegisterRequestValidator : AbstractValidator<RegisterRequestDto>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(8).MaximumLength(100);
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Role)
            .Must(r => new[] { UserRoles.Seller, UserRoles.Vendor, UserRoles.Customer }.Contains(r))
            .WithMessage("Role must be Seller or Customer.");
        RuleFor(x => x.StoreName)
            .NotEmpty()
            .When(x => x.Role is UserRoles.Seller or UserRoles.Vendor)
            .WithMessage("Store name is required for seller registration.");
    }
}
