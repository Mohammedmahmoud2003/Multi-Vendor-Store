using Microsoft.AspNetCore.Identity;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Persistence.Seeders;

public static class RoleSeeder
{
    public static async Task SeedAsync(RoleManager<IdentityRole<Guid>> roleManager)
    {
        string[] roles = [UserRoles.Admin, UserRoles.Seller, UserRoles.Customer];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
            }
        }
    }
}
