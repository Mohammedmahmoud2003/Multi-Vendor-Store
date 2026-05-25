using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Persistence.Context;

namespace MultiVendorECommerce.Persistence.Seeders;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<ApplicationDbContext>>();

        await context.Database.MigrateAsync();

        await RoleSeeder.SeedAsync(roleManager);
        await CategorySeeder.SeedAsync(context);
        await CouponSeeder.SeedAsync(context);
        await UserSeeder.SeedAsync(context, userManager);
        await OrderSeeder.SeedAsync(context);

        logger.LogInformation("Database seeding completed successfully.");
    }
}
