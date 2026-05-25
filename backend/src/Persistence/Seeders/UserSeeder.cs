using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Persistence.Context;

namespace MultiVendorECommerce.Persistence.Seeders;

public static class UserSeeder
{
    public static async Task SeedAsync(
        ApplicationDbContext context,
        UserManager<ApplicationUser> userManager)
    {
        if (await context.Users.AnyAsync(u => u.Email == "admin@marketplace.local"))
        {
            return;
        }

        var admin = new ApplicationUser
        {
            UserName = "admin@marketplace.local",
            Email = "admin@marketplace.local",
            FirstName = "System",
            LastName = "Admin",
            EmailConfirmed = true,
            IsActive = true
        };

        await userManager.CreateAsync(admin, "Admin@12345");
        await userManager.AddToRoleAsync(admin, UserRoles.Admin);
        admin.EmailConfirmed = true;
        await userManager.UpdateAsync(admin);

        var customer = new ApplicationUser
        {
            UserName = "customer@marketplace.local",
            Email = "customer@marketplace.local",
            FirstName = "Jane",
            LastName = "Shopper",
            EmailConfirmed = true,
            IsActive = true
        };

        await userManager.CreateAsync(customer, "Customer@12345");
        await userManager.AddToRoleAsync(customer, UserRoles.Customer);
        customer.EmailConfirmed = true;
        await userManager.UpdateAsync(customer);

        context.Carts.Add(new Cart { UserId = customer.Id });
        context.Addresses.Add(new Address
        {
            UserId = customer.Id,
            Label = "Home",
            AddressType = AddressType.Shipping,
            Street = "123 Main Street",
            City = "New York",
            State = "NY",
            Country = "USA",
            PostalCode = "10001",
            IsDefault = true
        });

        var sellerUser = new ApplicationUser
        {
            UserName = "seller@marketplace.local",
            Email = "seller@marketplace.local",
            FirstName = "Tech",
            LastName = "Hub",
            EmailConfirmed = true,
            IsActive = true
        };

        await userManager.CreateAsync(sellerUser, "Seller@12345");
        await userManager.AddToRoleAsync(sellerUser, UserRoles.Seller);
        sellerUser.EmailConfirmed = true;
        await userManager.UpdateAsync(sellerUser);

        var seller = new Seller
        {
            UserId = sellerUser.Id,
            StoreName = "Tech Hub Store",
            Slug = "tech-hub-store",
            Description = "Premium electronics and accessories",
            BusinessEmail = "seller@marketplace.local",
            IsApproved = true,
            IsActive = true,
            CommissionRate = 12.5m
        };

        context.Sellers.Add(seller);
        await context.SaveChangesAsync();

        await ProductSeeder.SeedAsync(context, seller.Id);
    }
}
