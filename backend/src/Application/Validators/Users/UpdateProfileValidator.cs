using FluentValidation;
using MultiVendorECommerce.Application.DTOs.Users;

namespace MultiVendorECommerce.Application.Validators.Users;

public class UpdateProfileValidator : AbstractValidator<UpdateProfileDto>
{
    public UpdateProfileValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
    }
}
