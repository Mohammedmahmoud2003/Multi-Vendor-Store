using Microsoft.AspNetCore.Identity;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;

namespace MultiVendorECommerce.Infrastructure.Services;

public class UserLookupService : IUserLookupService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserLookupService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<(string Email, string DisplayName)> GetUserContactAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
        {
            return (string.Empty, "Customer");
        }

        return (user.Email ?? string.Empty, FormatName(user));
    }

    public async Task<IReadOnlyDictionary<Guid, (string Email, string DisplayName)>> GetUsersContactAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken = default)
    {
        var result = new Dictionary<Guid, (string Email, string DisplayName)>();
        foreach (var userId in userIds.Distinct())
        {
            result[userId] = await GetUserContactAsync(userId, cancellationToken);
        }

        return result;
    }

    private static string FormatName(ApplicationUser user)
    {
        var name = $"{user.FirstName} {user.LastName}".Trim();
        return string.IsNullOrWhiteSpace(name) ? user.Email ?? "Customer" : name;
    }
}
