using Microsoft.EntityFrameworkCore;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Persistence.Context;

namespace MultiVendorECommerce.Persistence.Seeders;

public static class CouponSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (await context.Coupons.AnyAsync())
        {
            return;
        }

        var now = DateTime.UtcNow;

        context.Coupons.AddRange(
            new Coupon
            {
                Code = "WELCOME10",
                Name = "Welcome Discount",
                Description = "10% off first order",
                DiscountType = DiscountType.Percentage,
                DiscountValue = 10,
                MinimumOrderAmount = 50,
                MaximumDiscountAmount = 100,
                UsageLimit = 1000,
                ValidFrom = now.AddDays(-30),
                ValidTo = now.AddYears(1),
                IsActive = true
            },
            new Coupon
            {
                Code = "FLAT25",
                Name = "Flat $25 Off",
                Description = "$25 off orders over $150",
                DiscountType = DiscountType.FixedAmount,
                DiscountValue = 25,
                MinimumOrderAmount = 150,
                UsageLimit = 500,
                ValidFrom = now.AddDays(-7),
                ValidTo = now.AddMonths(6),
                IsActive = true
            },
            new Coupon
            {
                Code = "FREESHIP",
                Name = "Free Shipping",
                Description = "Waives standard shipping fee",
                DiscountType = DiscountType.FixedAmount,
                DiscountValue = 15,
                MinimumOrderAmount = 75,
                ValidFrom = now,
                ValidTo = now.AddMonths(3),
                IsActive = true
            });

        await context.SaveChangesAsync();
    }
}
