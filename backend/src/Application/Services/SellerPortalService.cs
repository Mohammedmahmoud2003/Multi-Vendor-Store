using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Sellers;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class SellerPortalService : ISellerPortalService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserLookupService _userLookup;

    public SellerPortalService(IUnitOfWork unitOfWork, IUserLookupService userLookup)
    {
        _unitOfWork = unitOfWork;
        _userLookup = userLookup;
    }

    public async Task<SellerDashboardDto> GetDashboardAsync(
        Guid userId,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var seller = await GetSellerForUserAsync(userId, cancellationToken);
        var range = ResolveRange(from, to);
        var data = await BuildDashboardAsync(seller, range.From, range.To, cancellationToken);
        return data;
    }

    public async Task<SellerEarningsDto> GetEarningsAsync(
        Guid userId,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var seller = await GetSellerForUserAsync(userId, cancellationToken);
        var range = ResolveRange(from, to);
        return await BuildEarningsAsync(seller, range.From, range.To, cancellationToken);
    }

    public async Task<SellerReportsDto> GetReportsAsync(
        Guid userId,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var seller = await GetSellerForUserAsync(userId, cancellationToken);
        var range = ResolveRange(from, to);
        return await BuildReportsAsync(seller, range.From, range.To, cancellationToken);
    }

    public async Task<PaginatedResult<SellerPayoutSummaryDto>> GetPayoutsAsync(
        Guid userId,
        PaginationQuery query,
        string? status,
        CancellationToken cancellationToken = default)
    {
        var seller = await GetSellerForUserAsync(userId, cancellationToken);
        var payouts = await _unitOfWork.Repository<SellerPayout>()
            .FindAsync(p => p.SellerId == seller.Id && !p.IsDeleted, cancellationToken);

        var filtered = payouts.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<PayoutStatus>(status, true, out var parsed))
        {
            filtered = filtered.Where(p => p.Status == parsed);
        }

        var ordered = filtered.OrderByDescending(p => p.RequestedAt).ToList();
        var page = ordered
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(MapPayoutSummary)
            .ToList();

        return PaginatedResult<SellerPayoutSummaryDto>.Create(page, ordered.Count, query.PageNumber, query.PageSize);
    }

    public async Task<SellerPayoutRequestResultDto> RequestPayoutAsync(
        Guid userId,
        CreateSellerPayoutRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var seller = await GetSellerForUserAsync(userId, cancellationToken);
        var earnings = await BuildEarningsAsync(seller, null, null, cancellationToken);

        if (request.Amount <= 0)
        {
            throw new BadRequestException("Payout amount must be greater than zero.");
        }

        if (request.Amount > earnings.AvailableBalance)
        {
            throw new BadRequestException("Requested amount exceeds available balance.");
        }

        if (!Enum.TryParse<PayoutMethod>(request.Method, true, out var method))
        {
            throw new BadRequestException("Invalid payout method.");
        }

        var payout = new SellerPayout
        {
            SellerId = seller.Id,
            PayoutReference = BuildPayoutReference(),
            Amount = request.Amount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.Trim().ToUpperInvariant(),
            Method = method,
            Status = PayoutStatus.Pending,
            Note = request.Note?.Trim(),
            RequestedAt = DateTime.UtcNow
        };

        await _unitOfWork.Repository<SellerPayout>().AddAsync(payout, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new SellerPayoutRequestResultDto
        {
            Payout = MapPayoutSummary(payout),
            AvailableBalance = earnings.AvailableBalance - request.Amount
        };
    }

    private async Task<SellerDashboardDto> BuildDashboardAsync(
        Seller seller,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        var products = await _unitOfWork.Products.FindAsync(p => p.SellerId == seller.Id && !p.IsDeleted, cancellationToken);
        var orders = await _unitOfWork.Orders.FindAsync(o => o.SellerId == seller.Id && !o.IsDeleted, cancellationToken);
        var orderIds = orders.Select(o => o.Id).ToList();
        var orderItems = await _unitOfWork.Repository<OrderItem>().FindAsync(i => orderIds.Contains(i.OrderId) && !i.IsDeleted, cancellationToken);
        var payouts = await _unitOfWork.Repository<SellerPayout>().FindAsync(p => p.SellerId == seller.Id && !p.IsDeleted, cancellationToken);

        var earnings = await BuildEarningsAsync(seller, from, to, cancellationToken);
        var customerIds = orders.Select(o => o.CustomerId).Distinct().ToList();
        var contacts = await _userLookup.GetUsersContactAsync(customerIds, cancellationToken);
        var itemCounts = orderItems.GroupBy(i => i.OrderId).ToDictionary(g => g.Key, g => g.Count());
        var orderLookup = orders.ToDictionary(o => o.Id);
        var revenueByDay = BuildRevenueChart(orders, from, to);
        var ordersByStatus = Enum.GetValues<OrderStatus>()
            .Select(s => new SellerCountDto
            {
                Label = s.ToString(),
                Count = orders.Count(o => o.Status == s)
            })
            .Where(x => x.Count > 0)
            .ToList();

        var topProducts = BuildTopProducts(products, orderItems);
        var recentOrders = orders
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .Select(o =>
            {
                contacts.TryGetValue(o.CustomerId, out var customer);
                return new SellerOrderSummaryDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = customer.DisplayName,
                    CustomerEmail = customer.Email,
                    Status = o.Status.ToString(),
                    PaymentStatus = o.PaymentStatus.ToString(),
                    TotalAmount = o.TotalAmount,
                    ItemCount = itemCounts.GetValueOrDefault(o.Id),
                    CreatedAt = o.CreatedAt
                };
            })
            .ToList();

        var recentProducts = products
            .OrderByDescending(p => p.CreatedAt)
            .Take(5)
            .Select(MapProductSummary)
            .ToList();

        return new SellerDashboardDto
        {
            StoreName = seller.StoreName,
            IsApproved = seller.IsApproved,
            IsActive = seller.IsActive,
            CommissionRate = seller.CommissionRate,
            TotalProducts = products.Count,
            ActiveProducts = products.Count(p => p.IsActive),
            LowStockProducts = products.Count(p => p.StockQuantity <= p.LowStockThreshold),
            TotalOrders = orders.Count,
            PendingOrders = orders.Count(o => o.Status == OrderStatus.Pending),
            DeliveredOrders = orders.Count(o => o.Status == OrderStatus.Delivered),
            GrossRevenue = earnings.GrossRevenue,
            NetEarnings = earnings.NetEarnings,
            PaidOut = earnings.PaidOut,
            PendingPayout = earnings.PendingPayout,
            AvailableBalance = earnings.AvailableBalance,
            RevenueChart = revenueByDay,
            OrdersByStatus = ordersByStatus,
            TopProducts = topProducts,
            RecentOrders = recentOrders,
            RecentProducts = recentProducts,
            RecentPayouts = payouts
                .OrderByDescending(p => p.RequestedAt)
                .Take(5)
                .Select(MapPayoutSummary)
                .ToList()
        };
    }

    private async Task<SellerEarningsDto> BuildEarningsAsync(
        Seller seller,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken)
    {
        var range = ResolveRange(from, to);
        var orders = await _unitOfWork.Orders.FindAsync(
            o => o.SellerId == seller.Id && !o.IsDeleted,
            cancellationToken);

        var settledOrders = orders
            .Where(o => o.PaymentStatus is PaymentStatus.Captured or PaymentStatus.Authorized || o.Status == OrderStatus.Delivered)
            .Where(o => o.CreatedAt >= range.From && o.CreatedAt <= range.To)
            .ToList();

        var grossRevenue = settledOrders.Sum(o => o.TotalAmount);
        var commissionAmount = Math.Round(grossRevenue * seller.CommissionRate / 100m, 2);
        var netEarnings = grossRevenue - commissionAmount;

        var payouts = await _unitOfWork.Repository<SellerPayout>()
            .FindAsync(p => p.SellerId == seller.Id && !p.IsDeleted, cancellationToken);

        var paidOut = payouts
            .Where(p => p.Status == PayoutStatus.Paid)
            .Sum(p => p.Amount);

        var pendingPayout = payouts
            .Where(p => p.Status is PayoutStatus.Pending or PayoutStatus.Approved or PayoutStatus.Processing)
            .Sum(p => p.Amount);

        var availableBalance = Math.Max(0m, netEarnings - pendingPayout - paidOut);
        var averageOrderValue = settledOrders.Count > 0
            ? Math.Round(grossRevenue / settledOrders.Count, 2)
            : 0m;

        return new SellerEarningsDto
        {
            From = range.From,
            To = range.To,
            GrossRevenue = grossRevenue,
            CommissionAmount = commissionAmount,
            NetEarnings = netEarnings,
            PaidOut = paidOut,
            PendingPayout = pendingPayout,
            AvailableBalance = availableBalance,
            AverageOrderValue = averageOrderValue,
            RevenueChart = BuildRevenueChart(settledOrders, range.From, range.To)
        };
    }

    private async Task<SellerReportsDto> BuildReportsAsync(
        Seller seller,
        DateTime from,
        DateTime to,
        CancellationToken cancellationToken)
    {
        var products = await _unitOfWork.Products.FindAsync(p => p.SellerId == seller.Id && !p.IsDeleted, cancellationToken);
        var orders = await _unitOfWork.Orders.FindAsync(o => o.SellerId == seller.Id && !o.IsDeleted, cancellationToken);
        var orderItems = await _unitOfWork.Repository<OrderItem>()
            .FindAsync(i => orders.Select(o => o.Id).Contains(i.OrderId) && !i.IsDeleted, cancellationToken);
        var payouts = await _unitOfWork.Repository<SellerPayout>()
            .FindAsync(p => p.SellerId == seller.Id && !p.IsDeleted, cancellationToken);

        var earnings = await BuildEarningsAsync(seller, from, to, cancellationToken);
        var lowStockProducts = products
            .Where(p => p.StockQuantity <= p.LowStockThreshold)
            .OrderBy(p => p.StockQuantity)
            .Select(MapProductSummary)
            .ToList();

        var ordersInRange = orders.Where(o => o.CreatedAt >= from && o.CreatedAt <= to).ToList();
        var ordersByStatus = Enum.GetValues<OrderStatus>()
            .Select(s => new SellerCountDto
            {
                Label = s.ToString(),
                Count = ordersInRange.Count(o => o.Status == s)
            })
            .Where(x => x.Count > 0)
            .ToList();

        var itemCounts = orderItems.GroupBy(i => i.OrderId).ToDictionary(g => g.Key, g => g.Count());
        var contacts = await _userLookup.GetUsersContactAsync(ordersInRange.Select(o => o.CustomerId).Distinct(), cancellationToken);

        var recentOrders = ordersInRange
            .OrderByDescending(o => o.CreatedAt)
            .Take(10)
            .Select(o =>
            {
                contacts.TryGetValue(o.CustomerId, out var customer);
                return new SellerOrderSummaryDto
                {
                    Id = o.Id,
                    OrderNumber = o.OrderNumber,
                    CustomerName = customer.DisplayName,
                    CustomerEmail = customer.Email,
                    Status = o.Status.ToString(),
                    PaymentStatus = o.PaymentStatus.ToString(),
                    TotalAmount = o.TotalAmount,
                    ItemCount = itemCounts.GetValueOrDefault(o.Id),
                    CreatedAt = o.CreatedAt
                };
            })
            .ToList();

        return new SellerReportsDto
        {
            From = from,
            To = to,
            GrossRevenue = earnings.GrossRevenue,
            CommissionAmount = earnings.CommissionAmount,
            NetEarnings = earnings.NetEarnings,
            PaidOut = earnings.PaidOut,
            PendingPayout = earnings.PendingPayout,
            AvailableBalance = earnings.AvailableBalance,
            AverageOrderValue = earnings.AverageOrderValue,
            TotalOrders = ordersInRange.Count,
            DeliveredOrders = ordersInRange.Count(o => o.Status == OrderStatus.Delivered),
            CancelledOrders = ordersInRange.Count(o => o.Status == OrderStatus.Cancelled),
            LowStockProducts = lowStockProducts.Count,
            RevenueChart = earnings.RevenueChart,
            OrdersByStatus = ordersByStatus,
            TopProducts = BuildTopProducts(products, orderItems),
            LowStockProductList = lowStockProducts,
            RecentOrders = recentOrders,
            Payouts = payouts
                .OrderByDescending(p => p.RequestedAt)
                .Take(20)
                .Select(MapPayoutSummary)
                .ToList()
        };
    }

    private static IReadOnlyList<SellerChartPointDto> BuildRevenueChart(
        IEnumerable<Order> orders,
        DateTime from,
        DateTime to)
    {
        var days = Math.Max(1, (to.Date - from.Date).Days + 1);
        return Enumerable.Range(0, days)
            .Select(offset =>
            {
                var day = from.Date.AddDays(offset);
                var dayOrders = orders.Where(o => o.CreatedAt.Date == day).ToList();
                return new SellerChartPointDto
                {
                    Label = day.ToString("MMM d"),
                    Revenue = dayOrders.Sum(o => o.TotalAmount),
                    OrderCount = dayOrders.Count
                };
            })
            .ToList();
    }

    private static IReadOnlyList<SellerTopProductDto> BuildTopProducts(
        IEnumerable<Product> products,
        IEnumerable<OrderItem> orderItems)
    {
        var productLookup = products.ToDictionary(p => p.Id);
        return orderItems
            .GroupBy(i => new { i.ProductId, i.ProductName, i.Sku })
            .Select(g =>
            {
                productLookup.TryGetValue(g.Key.ProductId, out var product);
                return new SellerTopProductDto
                {
                    ProductId = g.Key.ProductId,
                    ProductName = g.Key.ProductName,
                    Sku = g.Key.Sku,
                    QuantitySold = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.LineTotal),
                    StockQuantity = product?.StockQuantity ?? 0,
                    IsLowStock = product is not null && product.StockQuantity <= product.LowStockThreshold
                };
            })
            .OrderByDescending(x => x.Revenue)
            .Take(10)
            .ToList();
    }

    private async Task<Seller> GetSellerForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var sellers = await _unitOfWork.Sellers.FindAsync(s => s.UserId == userId && !s.IsDeleted, cancellationToken);
        return sellers.FirstOrDefault()
            ?? throw new NotFoundException("Seller profile not found for current user.");
    }

    private static SellerPayoutSummaryDto MapPayoutSummary(SellerPayout payout) => new()
    {
        Id = payout.Id,
        PayoutReference = payout.PayoutReference,
        Amount = payout.Amount,
        Currency = payout.Currency,
        Method = payout.Method.ToString(),
        Status = payout.Status.ToString(),
        Note = payout.Note,
        FailureReason = payout.FailureReason,
        RequestedAt = payout.RequestedAt,
        ProcessedAt = payout.ProcessedAt
    };

    private static string BuildPayoutReference()
    {
        var reference = $"PO-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid():N}";
        return reference.Length > 40 ? reference[..40] : reference;
    }

    private static SellerProductSummaryDto MapProductSummary(Product product)
    {
        var primaryImage = product.Images?
            .Where(i => !i.IsDeleted)
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.DisplayOrder)
            .FirstOrDefault();

        return new SellerProductSummaryDto
        {
            Id = product.Id,
            Name = product.Name,
            Sku = product.Sku,
            Price = product.Price,
            StockQuantity = product.StockQuantity,
            LowStockThreshold = product.LowStockThreshold,
            IsActive = product.IsActive,
            IsFeatured = product.IsFeatured,
            PrimaryImageUrl = primaryImage?.ImageUrl,
            TotalSold = product.TotalSold
        };
    }

    private static (DateTime From, DateTime To) ResolveRange(DateTime? from, DateTime? to)
    {
        var end = (to ?? DateTime.UtcNow).Date.AddDays(1).AddTicks(-1);
        var start = (from ?? end.AddDays(-30)).Date;
        return (start, end);
    }
}
