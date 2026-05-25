using MultiVendorECommerce.Application.DTOs.Admin;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class AdminAnalyticsService : IAdminAnalyticsService
{
    private readonly IUnitOfWork _unitOfWork;

    public AdminAnalyticsService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AdminAnalyticsOverviewDto> GetOverviewAsync(
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var toDate = to ?? DateTime.UtcNow;
        var fromDate = from ?? toDate.AddDays(-30);

        var orders = (await _unitOfWork.Orders.FindAsync(o => !o.IsDeleted, cancellationToken))
            .Where(o => o.CreatedAt >= fromDate && o.CreatedAt <= toDate)
            .ToList();

        var completedOrders = orders.Where(o => o.Status != OrderStatus.Cancelled).ToList();
        var totalRevenue = completedOrders.Sum(o => o.TotalAmount);

        var orderItems = await _unitOfWork.Repository<OrderItem>()
            .FindAsync(i => !i.IsDeleted, cancellationToken);
        var orderIds = completedOrders.Select(o => o.Id).ToHashSet();
        var itemsInRange = orderItems.Where(i => orderIds.Contains(i.OrderId)).ToList();

        var products = await _unitOfWork.Products.FindAsync(p => !p.IsDeleted, cancellationToken);
        var sellers = await _unitOfWork.Sellers.FindAsync(s => !s.IsDeleted, cancellationToken);

        var revenueChart = Enumerable.Range(0, Math.Min(30, (toDate - fromDate).Days + 1))
            .Select(offset =>
            {
                var day = fromDate.Date.AddDays(offset);
                var dayOrders = completedOrders.Where(o => o.CreatedAt.Date == day).ToList();
                return new RevenueChartPointDto
                {
                    Label = day.ToString("MMM d"),
                    Revenue = dayOrders.Sum(o => o.TotalAmount),
                    OrderCount = dayOrders.Count
                };
            })
            .ToList();

        var ordersByStatus = Enum.GetValues<OrderStatus>()
            .Select(status => new OrdersByStatusDto
            {
                Status = status.ToString(),
                Count = orders.Count(o => o.Status == status)
            })
            .Where(x => x.Count > 0)
            .ToList();

        var topProducts = itemsInRange
            .GroupBy(i => new { i.ProductId, i.ProductName })
            .Select(g => new TopProductDto
            {
                ProductId = g.Key.ProductId,
                ProductName = g.Key.ProductName,
                QuantitySold = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.LineTotal)
            })
            .OrderByDescending(p => p.Revenue)
            .Take(10)
            .ToList();

        var sellerLookup = sellers.ToDictionary(s => s.Id, s => s.StoreName);
        var topSellers = completedOrders
            .GroupBy(o => o.SellerId)
            .Select(g => new TopSellerDto
            {
                SellerId = g.Key,
                StoreName = sellerLookup.GetValueOrDefault(g.Key, "Unknown"),
                OrderCount = g.Count(),
                Revenue = g.Sum(o => o.TotalAmount)
            })
            .OrderByDescending(s => s.Revenue)
            .Take(10)
            .ToList();

        var customerOrderCount = completedOrders.Select(o => o.CustomerId).Distinct().Count();

        return new AdminAnalyticsOverviewDto
        {
            TotalRevenue = totalRevenue,
            TotalOrders = completedOrders.Count,
            TotalCustomers = customerOrderCount,
            TotalProducts = products.Count(p => p.IsActive),
            TotalSellers = sellers.Count(s => s.IsActive),
            PendingOrders = orders.Count(o => o.Status == OrderStatus.Pending),
            AverageOrderValue = completedOrders.Count > 0
                ? Math.Round(totalRevenue / completedOrders.Count, 2)
                : 0,
            RevenueChart = revenueChart,
            OrdersByStatus = ordersByStatus,
            TopProducts = topProducts,
            TopSellers = topSellers
        };
    }
}
