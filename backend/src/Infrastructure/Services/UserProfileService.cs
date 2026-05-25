using Microsoft.AspNetCore.Identity;
using MultiVendorECommerce.Application.DTOs.Users;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Infrastructure.Services;

public class UserProfileService : IUserProfileService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;

    public UserProfileService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork)
    {
        _userManager = userManager;
        _unitOfWork = unitOfWork;
    }

    public async Task<ProfileDto> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException(nameof(ApplicationUser), userId);

        return await MapToDtoAsync(user, cancellationToken);
    }

    public async Task<ProfileDto> UpdateProfileAsync(
        Guid userId,
        UpdateProfileDto dto,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException(nameof(ApplicationUser), userId);

        user.FirstName = dto.FirstName.Trim();
        user.LastName = dto.LastName.Trim();
        user.UpdatedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new BadRequestException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        return await MapToDtoAsync(user, cancellationToken);
    }

    public async Task<ProfileDto> UpdateProfileImageAsync(
        Guid userId,
        string imageUrl,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException(nameof(ApplicationUser), userId);

        user.ProfileImageUrl = imageUrl;
        user.UpdatedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new BadRequestException(string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        return await MapToDtoAsync(user, cancellationToken);
    }

    public async Task<ProfileDto> RequestVendorAsync(
        Guid userId,
        CreateVendorRequestDto dto,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException(nameof(ApplicationUser), userId);

        var storeName = dto.StoreName.Trim();
        if (string.IsNullOrWhiteSpace(storeName))
        {
            throw new BadRequestException("Store name is required.");
        }

        var sellers = await _unitOfWork.Sellers.FindAsync(s => s.UserId == user.Id && !s.IsDeleted, cancellationToken);
        var seller = sellers.FirstOrDefault();
        if (seller is not null && seller.IsApproved)
        {
            throw new BadRequestException("Your vendor account is already approved.");
        }

        if (seller is null)
        {
            await _unitOfWork.Sellers.AddAsync(new Seller
            {
                UserId = user.Id,
                StoreName = storeName,
                Slug = Slugify(storeName),
                IsApproved = false,
                IsActive = true
            }, cancellationToken);
        }
        else
        {
            seller.StoreName = storeName;
            seller.Slug = Slugify(storeName);
            seller.IsApproved = false;
            seller.IsActive = true;
            seller.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Sellers.UpdateAsync(seller, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return await MapToDtoAsync(user, cancellationToken);
    }

    private async Task<ProfileDto> MapToDtoAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        var roles = await _userManager.GetRolesAsync(user);
        var sellers = await _unitOfWork.Sellers.FindAsync(s => s.UserId == user.Id && !s.IsDeleted, cancellationToken);
        var seller = sellers.FirstOrDefault();
        var sellerStatus = seller is null
            ? null
            : seller.IsApproved
                ? "Approved"
                : seller.IsActive
                    ? "Pending"
                    : "Rejected";

        return new ProfileDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            ProfileImageUrl = user.ProfileImageUrl,
            EmailConfirmed = user.EmailConfirmed,
            Roles = roles.ToList(),
            SellerStoreName = seller?.StoreName,
            SellerIsApproved = seller?.IsApproved,
            SellerStatus = sellerStatus
        };
    }

    private static string Slugify(string value) =>
        value.ToLowerInvariant().Replace(" ", "-").Trim();
}
