using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Admin;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Persistence.Context;

namespace MultiVendorECommerce.Infrastructure.Services;

public class AdminUserService : IAdminUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole<Guid>> _roleManager;
    private readonly ApplicationDbContext _dbContext;

    public AdminUserService(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole<Guid>> roleManager,
        ApplicationDbContext dbContext)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _dbContext = dbContext;
    }

    public async Task<PaginatedResult<AdminUserListDto>> GetUsersAsync(
        PaginationQuery query,
        string? role,
        bool includeDeleted,
        CancellationToken cancellationToken = default)
    {
        var usersQuery = _dbContext.Users.AsQueryable();

        if (!includeDeleted)
        {
            usersQuery = usersQuery.Where(u => !u.IsDeleted);
        }

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var term = query.SearchTerm.ToLowerInvariant();
            usersQuery = usersQuery.Where(u =>
                (u.Email != null && u.Email.ToLower().Contains(term)) ||
                u.FirstName.ToLower().Contains(term) ||
                u.LastName.ToLower().Contains(term));
        }

        var allUsers = await usersQuery.OrderByDescending(u => u.CreatedAt).ToListAsync(cancellationToken);
        var mapped = new List<AdminUserListDto>();

        foreach (var user in allUsers)
        {
            var roles = await _userManager.GetRolesAsync(user);
            if (!string.IsNullOrWhiteSpace(role) &&
                !roles.Any(r => r.Equals(role, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            mapped.Add(await MapUserAsync(user, roles));
        }

        var totalCount = mapped.Count;
        var page = mapped
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        return PaginatedResult<AdminUserListDto>.Create(page, totalCount, query.PageNumber, query.PageSize);
    }

    public async Task<AdminUserListDto> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(id);
        var roles = await _userManager.GetRolesAsync(user);
        return await MapUserAsync(user, roles);
    }

    public async Task<AdminUserListDto> UpdateUserAsync(
        Guid id,
        UpdateAdminUserDto dto,
        CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(id);

        if (!string.IsNullOrWhiteSpace(dto.FirstName))
        {
            user.FirstName = dto.FirstName;
        }

        if (!string.IsNullOrWhiteSpace(dto.LastName))
        {
            user.LastName = dto.LastName;
        }

        if (dto.IsActive.HasValue)
        {
            user.IsActive = dto.IsActive.Value;
            if (!dto.IsActive.Value)
            {
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            }
            else if (!await _userManager.IsLockedOutAsync(user) || user.IsDeleted)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
            }
        }

        user.UpdatedAt = DateTime.UtcNow;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            throw new BadRequestException(result.Errors.Select(e => e.Description));
        }

        var roles = await _userManager.GetRolesAsync(user);
        return await MapUserAsync(user, roles);
    }

    public async Task<AdminUserListDto> UpdateUserRolesAsync(
        Guid id,
        UpdateAdminUserRolesDto dto,
        Guid actingUserId,
        CancellationToken cancellationToken = default)
    {
        if (id == actingUserId && !dto.Roles.Contains(UserRoles.Admin, StringComparer.OrdinalIgnoreCase))
        {
            throw new BadRequestException("You cannot remove your own Admin role.");
        }

        var user = await GetUserOrThrowAsync(id);
        var currentRoles = await _userManager.GetRolesAsync(user);

        foreach (var role in currentRoles.Where(r => !dto.Roles.Contains(r, StringComparer.OrdinalIgnoreCase)))
        {
            await _userManager.RemoveFromRoleAsync(user, role);
        }

        foreach (var role in dto.Roles.Where(r => !currentRoles.Contains(r, StringComparer.OrdinalIgnoreCase)))
        {
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }

            await _userManager.AddToRoleAsync(user, role);
        }

        var roles = await _userManager.GetRolesAsync(user);
        return await MapUserAsync(user, roles);
    }

    public async Task<AdminUserListDto> ApproveSellerAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(id);
        var roles = await _userManager.GetRolesAsync(user);

        var seller = await _dbContext.Sellers.FirstOrDefaultAsync(s => s.UserId == user.Id, cancellationToken)
            ?? throw new BadRequestException("Seller profile not found for this user.");

        seller.IsApproved = true;
        seller.IsActive = true;
        seller.UpdatedAt = DateTime.UtcNow;
        _dbContext.Sellers.Update(seller);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (!roles.Any(r => r.Equals(UserRoles.Seller, StringComparison.OrdinalIgnoreCase)))
        {
            if (!await _roleManager.RoleExistsAsync(UserRoles.Seller))
            {
                await _roleManager.CreateAsync(new IdentityRole<Guid>(UserRoles.Seller));
            }

            await _userManager.AddToRoleAsync(user, UserRoles.Seller);
            roles = await _userManager.GetRolesAsync(user);
        }

        return await MapUserAsync(user, roles);
    }

    public async Task<AdminUserListDto> RejectSellerAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(id);
        var roles = await _userManager.GetRolesAsync(user);

        var seller = await _dbContext.Sellers.FirstOrDefaultAsync(s => s.UserId == user.Id, cancellationToken)
            ?? throw new BadRequestException("Seller profile not found for this user.");

        seller.IsApproved = false;
        seller.IsActive = false;
        seller.UpdatedAt = DateTime.UtcNow;
        _dbContext.Sellers.Update(seller);
        await _dbContext.SaveChangesAsync(cancellationToken);

        if (roles.Any(r => r.Equals(UserRoles.Seller, StringComparison.OrdinalIgnoreCase)))
        {
            await _userManager.RemoveFromRoleAsync(user, UserRoles.Seller);
            roles = await _userManager.GetRolesAsync(user);
        }

        return await MapUserAsync(user, roles);
    }

    public async Task RestrictUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(id);
        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
    }

    public async Task UnrestrictUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(id);
        if (user.IsDeleted)
        {
            throw new BadRequestException("Restore the user before removing restrictions.");
        }

        user.IsActive = true;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        await _userManager.SetLockoutEndDateAsync(user, null);
        await _userManager.ResetAccessFailedCountAsync(user);
    }

    public async Task SoftDeleteUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await GetUserOrThrowAsync(id);
        user.IsDeleted = true;
        user.DeletedAt = DateTime.UtcNow;
        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
    }

    public async Task RestoreUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await _dbContext.Users.FirstOrDefaultAsync(u => u.Id == id, cancellationToken)
            ?? throw new NotFoundException("User", id);

        user.IsDeleted = false;
        user.DeletedAt = null;
        user.IsActive = true;
        user.UpdatedAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        await _userManager.SetLockoutEndDateAsync(user, null);
    }

    private async Task<ApplicationUser> GetUserOrThrowAsync(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        return user ?? throw new NotFoundException("User", id);
    }

    private async Task<AdminUserListDto> MapUserAsync(ApplicationUser user, IList<string> roles)
    {
        var isLocked = await _userManager.IsLockedOutAsync(user);
        var seller = await _dbContext.Sellers.FirstOrDefaultAsync(s => s.UserId == user.Id && !s.IsDeleted);
        var sellerStatus = seller is null
            ? null
            : seller.IsApproved
                ? "Approved"
                : seller.IsActive
                    ? "Pending"
                    : "Rejected";
        return new AdminUserListDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            IsActive = user.IsActive,
            IsDeleted = user.IsDeleted,
            IsLockedOut = isLocked,
            EmailConfirmed = user.EmailConfirmed,
            Roles = roles.ToList(),
            SellerStoreName = seller?.StoreName,
            SellerIsApproved = seller?.IsApproved,
            SellerStatus = sellerStatus,
            CreatedAt = user.CreatedAt
        };
    }
}
