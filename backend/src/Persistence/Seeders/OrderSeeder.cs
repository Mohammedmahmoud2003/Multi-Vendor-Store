using Microsoft.EntityFrameworkCore;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Persistence.Context;

namespace MultiVendorECommerce.Persistence.Seeders;

public static class OrderSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context)
    {
        if (await context.Orders.AnyAsync())
        {
            return;
        }

        var customer = await context.Users.FirstOrDefaultAsync(u => u.Email == "customer@marketplace.local");
        var seller = await context.Sellers.FirstOrDefaultAsync();
        var products = await context.Products.Where(p => !p.IsDeleted).Take(2).ToListAsync();
        var address = await context.Addresses.FirstOrDefaultAsync(a => customer != null && a.UserId == customer.Id);

        if (customer is null || seller is null || products.Count == 0)
        {
            return;
        }

        var order = new Order
        {
            OrderNumber = $"ORD-{DateTime.UtcNow:yyyyMMdd}-1001",
            CustomerId = customer.Id,
            SellerId = seller.Id,
            ShippingAddressId = address?.Id,
            Status = OrderStatus.Delivered,
            PaymentStatus = PaymentStatus.Captured,
            SubTotal = products.Sum(p => p.Price),
            TaxAmount = 5.00m,
            ShippingAmount = 9.99m,
            TotalAmount = products.Sum(p => p.Price) + 5.00m + 9.99m,
            ShippingStreet = address?.Street ?? "123 Main Street",
            ShippingCity = address?.City ?? "New York",
            ShippingState = address?.State ?? "NY",
            ShippingCountry = address?.Country ?? "USA",
            ShippingPostalCode = address?.PostalCode ?? "10001",
            DeliveredAt = DateTime.UtcNow.AddDays(-3)
        };

        context.Orders.Add(order);
        await context.SaveChangesAsync();

        foreach (var product in products)
        {
            context.OrderItems.Add(new OrderItem
            {
                OrderId = order.Id,
                ProductId = product.Id,
                ProductName = product.Name,
                Sku = product.Sku,
                Quantity = 1,
                UnitPrice = product.Price,
                LineTotal = product.Price
            });
        }

        await context.SaveChangesAsync();
    }
}
