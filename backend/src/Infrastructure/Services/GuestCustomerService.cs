using Microsoft.AspNetCore.Identity;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Infrastructure.Services;

public class GuestCustomerService : IGuestCustomerService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;

    public GuestCustomerService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> GetOrCreateCustomerAsync(
        string email,
        string firstName,
        string lastName,
        CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var existing = await _userManager.FindByEmailAsync(normalizedEmail);
        if (existing is not null)
        {
            if (!await _userManager.IsInRoleAsync(existing, UserRoles.Customer))
            {
                await _userManager.AddToRoleAsync(existing, UserRoles.Customer);
            }

            return existing.Id;
        }

        var user = new ApplicationUser
        {
            UserName = normalizedEmail,
            Email = normalizedEmail,
            FirstName = firstName.Trim(),
            LastName = lastName.Trim(),
            EmailConfirmed = true
        };

        var password = $"Guest!{Guid.NewGuid():N}"[..20] + "aA1!";
        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            throw new Application.Exceptions.BadRequestException(
                result.Errors.Select(e => e.Description));
        }

        await _userManager.AddToRoleAsync(user, UserRoles.Customer);
        await _unitOfWork.Carts.AddAsync(new Cart { UserId = user.Id }, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return user.Id;
    }
}
