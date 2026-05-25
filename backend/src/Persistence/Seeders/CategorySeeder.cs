using Microsoft.EntityFrameworkCore;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Persistence.Context;

namespace MultiVendorECommerce.Persistence.Seeders;

public static class CategorySeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (await context.Categories.AnyAsync())
        {
            return;
        }

        var electronics = new Category
        {
            Name = "Electronics",
            Slug = "electronics",
            Description = "Phones, laptops, and gadgets",
            IsActive = true,
            DisplayOrder = 1
        };

        var fashion = new Category
        {
            Name = "Fashion",
            Slug = "fashion",
            Description = "Clothing and accessories",
            IsActive = true,
            DisplayOrder = 2
        };

        var home = new Category
        {
            Name = "Home & Garden",
            Slug = "home-garden",
            Description = "Furniture and decor",
            IsActive = true,
            DisplayOrder = 3
        };

        var sports = new Category
        {
            Name = "Sports",
            Slug = "sports",
            Description = "Fitness and outdoor gear",
            IsActive = true,
            DisplayOrder = 4
        };

        context.Categories.AddRange(electronics, fashion, home, sports);

        await context.SaveChangesAsync();

        context.Categories.AddRange(
            new Category
            {
                Name = "Smartphones",
                Slug = "smartphones",
                ParentCategoryId = electronics.Id,
                IsActive = true,
                DisplayOrder = 1
            },
            new Category
            {
                Name = "Men's Clothing",
                Slug = "mens-clothing",
                ParentCategoryId = fashion.Id,
                IsActive = true,
                DisplayOrder = 1
            });

        await context.SaveChangesAsync();
    }
}
