using Microsoft.EntityFrameworkCore;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Persistence.Context;

namespace MultiVendorECommerce.Persistence.Seeders;

public static class ProductSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, Guid sellerId)
    {
        if (await context.Products.AnyAsync(p => p.SellerId == sellerId))
        {
            return;
        }

        var electronics = await context.Categories.FirstAsync(c => c.Slug == "electronics");
        var smartphones = await context.Categories.FirstOrDefaultAsync(c => c.Slug == "smartphones")
            ?? electronics;

        var products = new[]
        {
            new Product
            {
                SellerId = sellerId,
                CategoryId = smartphones.Id,
                Name = "Pro Smartphone X",
                Slug = "pro-smartphone-x",
                Sku = "PHONE-001",
                Description = "Flagship smartphone with OLED display and 5G.",
                ShortDescription = "5G flagship phone",
                Price = 899.99m,
                CompareAtPrice = 999.99m,
                StockQuantity = 50,
                IsActive = true,
                IsFeatured = true
            },
            new Product
            {
                SellerId = sellerId,
                CategoryId = electronics.Id,
                Name = "Wireless Noise-Cancel Headphones",
                Slug = "wireless-headphones",
                Sku = "AUDIO-002",
                Description = "Premium ANC headphones with 30h battery.",
                Price = 249.99m,
                StockQuantity = 120,
                IsActive = true,
                IsFeatured = true
            },
            new Product
            {
                SellerId = sellerId,
                CategoryId = electronics.Id,
                Name = "Ultra Slim Laptop 14\"",
                Slug = "ultra-slim-laptop-14",
                Sku = "LAPTOP-003",
                Description = "Lightweight laptop for professionals.",
                Price = 1299.00m,
                StockQuantity = 25,
                IsActive = true
            }
        };

        context.Products.AddRange(products);
        await context.SaveChangesAsync();

        context.ProductImages.AddRange(
            new ProductImage
            {
                ProductId = products[0].Id,
                ImageUrl = "https://picsum.photos/seed/phone/800/600",
                AltText = "Pro Smartphone X",
                IsPrimary = true,
                DisplayOrder = 1
            },
            new ProductImage
            {
                ProductId = products[1].Id,
                ImageUrl = "https://picsum.photos/seed/headphones/800/600",
                AltText = "Wireless Headphones",
                IsPrimary = true,
                DisplayOrder = 1
            });

        await context.SaveChangesAsync();
    }
}
