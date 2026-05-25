namespace MultiVendorECommerce.Application.DTOs.Sellers;

public class SellerChartPointDto
{
    public string Label { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int OrderCount { get; set; }
}

public class SellerCountDto
{
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class SellerTopProductDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal Revenue { get; set; }
    public int StockQuantity { get; set; }
    public bool IsLowStock { get; set; }
}

public class SellerOrderSummaryDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int ItemCount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SellerProductSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public string? PrimaryImageUrl { get; set; }
    public int TotalSold { get; set; }
}

public class SellerPayoutSummaryDto
{
    public Guid Id { get; set; }
    public string PayoutReference { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? Note { get; set; }
    public string? FailureReason { get; set; }
    public DateTime RequestedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
}

public class SellerEarningsDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public decimal GrossRevenue { get; set; }
    public decimal CommissionAmount { get; set; }
    public decimal NetEarnings { get; set; }
    public decimal PaidOut { get; set; }
    public decimal PendingPayout { get; set; }
    public decimal AvailableBalance { get; set; }
    public decimal AverageOrderValue { get; set; }
    public IReadOnlyList<SellerChartPointDto> RevenueChart { get; set; } = [];
}

public class SellerDashboardDto
{
    public string StoreName { get; set; } = string.Empty;
    public bool IsApproved { get; set; }
    public bool IsActive { get; set; }
    public decimal CommissionRate { get; set; }
    public int TotalProducts { get; set; }
    public int ActiveProducts { get; set; }
    public int LowStockProducts { get; set; }
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int DeliveredOrders { get; set; }
    public decimal GrossRevenue { get; set; }
    public decimal NetEarnings { get; set; }
    public decimal PaidOut { get; set; }
    public decimal PendingPayout { get; set; }
    public decimal AvailableBalance { get; set; }
    public IReadOnlyList<SellerChartPointDto> RevenueChart { get; set; } = [];
    public IReadOnlyList<SellerCountDto> OrdersByStatus { get; set; } = [];
    public IReadOnlyList<SellerTopProductDto> TopProducts { get; set; } = [];
    public IReadOnlyList<SellerOrderSummaryDto> RecentOrders { get; set; } = [];
    public IReadOnlyList<SellerProductSummaryDto> RecentProducts { get; set; } = [];
    public IReadOnlyList<SellerPayoutSummaryDto> RecentPayouts { get; set; } = [];
}

public class SellerReportsDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public decimal GrossRevenue { get; set; }
    public decimal CommissionAmount { get; set; }
    public decimal NetEarnings { get; set; }
    public decimal PaidOut { get; set; }
    public decimal PendingPayout { get; set; }
    public decimal AvailableBalance { get; set; }
    public decimal AverageOrderValue { get; set; }
    public int TotalOrders { get; set; }
    public int DeliveredOrders { get; set; }
    public int CancelledOrders { get; set; }
    public int LowStockProducts { get; set; }
    public IReadOnlyList<SellerChartPointDto> RevenueChart { get; set; } = [];
    public IReadOnlyList<SellerCountDto> OrdersByStatus { get; set; } = [];
    public IReadOnlyList<SellerTopProductDto> TopProducts { get; set; } = [];
    public IReadOnlyList<SellerProductSummaryDto> LowStockProductList { get; set; } = [];
    public IReadOnlyList<SellerOrderSummaryDto> RecentOrders { get; set; } = [];
    public IReadOnlyList<SellerPayoutSummaryDto> Payouts { get; set; } = [];
}

public class CreateSellerPayoutRequestDto
{
    public decimal Amount { get; set; }
    public string Method { get; set; } = "BankTransfer";
    public string? Note { get; set; }
    public string Currency { get; set; } = "USD";
}

public class SellerPayoutRequestResultDto
{
    public SellerPayoutSummaryDto Payout { get; set; } = new();
    public decimal AvailableBalance { get; set; }
}

