namespace MultiVendorECommerce.Application.DTOs.Admin;

public class AdminAnalyticsOverviewDto
{
    public decimal TotalRevenue { get; set; }
    public int TotalOrders { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalProducts { get; set; }
    public int TotalSellers { get; set; }
    public int PendingOrders { get; set; }
    public decimal AverageOrderValue { get; set; }
    public IReadOnlyList<RevenueChartPointDto> RevenueChart { get; set; } = [];
    public IReadOnlyList<OrdersByStatusDto> OrdersByStatus { get; set; } = [];
    public IReadOnlyList<TopProductDto> TopProducts { get; set; } = [];
    public IReadOnlyList<TopSellerDto> TopSellers { get; set; } = [];
}

public class RevenueChartPointDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int OrderCount { get; set; }
}

public class OrdersByStatusDto
{
    public string Status { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class TopProductDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}

public class TopSellerDto
{
    public Guid SellerId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public decimal Revenue { get; set; }
}
