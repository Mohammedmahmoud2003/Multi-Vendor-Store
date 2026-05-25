using AutoMapper;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Orders;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly IOrderNotificationService _orderNotificationService;
    private readonly IUserLookupService _userLookup;

    private static readonly OrderStatus[] TrackingSteps =
    [
        OrderStatus.Pending,
        OrderStatus.Processing,
        OrderStatus.Shipped,
        OrderStatus.Delivered
    ];

    public OrderService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        IOrderNotificationService orderNotificationService,
        IUserLookupService userLookup)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _orderNotificationService = orderNotificationService;
        _userLookup = userLookup;
    }

    public async Task<PaginatedResult<OrderSummaryDto>> GetMyOrdersAsync(
        Guid userId,
        PaginationQuery query,
        CancellationToken cancellationToken = default)
    {
        var orders = await _unitOfWork.Orders.FindAsync(
            o => o.CustomerId == userId && !o.IsDeleted,
            cancellationToken);

        return await MapOrderSummariesAsync(orders, query, cancellationToken);
    }

    public async Task<OrderDetailDto> GetOrderByIdAsync(
        Guid userId,
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await GetOrderOrThrowAsync(orderId, cancellationToken);

        if (order.CustomerId != userId)
        {
            throw new NotFoundException(nameof(Order), orderId);
        }

        return await MapOrderDetailAsync(order, cancellationToken);
    }

    public async Task<OrderTrackingDto> TrackOrderAsync(
        Guid userId,
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await GetOrderOrThrowAsync(orderId, cancellationToken);

        if (order.CustomerId != userId)
        {
            throw new NotFoundException(nameof(Order), orderId);
        }

        var sellers = await _unitOfWork.Sellers.FindAsync(s => s.Id == order.SellerId, cancellationToken);
        var history = await GetStatusHistoryAsync(orderId, cancellationToken);

        return new OrderTrackingDto
        {
            Id = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status.ToString(),
            PaymentStatus = order.PaymentStatus.ToString(),
            SellerName = sellers.FirstOrDefault()?.StoreName ?? string.Empty,
            TotalAmount = order.TotalAmount,
            CreatedAt = order.CreatedAt,
            ShippedAt = order.ShippedAt,
            DeliveredAt = order.DeliveredAt,
            StatusHistory = history,
            Steps = BuildTrackingSteps(order)
        };
    }

    public async Task<OrderDetailDto> CancelOrderAsync(
        Guid userId,
        Guid orderId,
        CancelOrderDto request,
        CancellationToken cancellationToken = default)
    {
        var order = await GetOrderOrThrowAsync(orderId, cancellationToken);

        if (order.CustomerId != userId)
        {
            throw new NotFoundException(nameof(Order), orderId);
        }

        if (!OrderStatusTransitions.CanCancel(order.Status))
        {
            throw new BadRequestException($"Order in status {order.Status} cannot be cancelled.");
        }

        return await ApplyStatusChangeAsync(
            order,
            OrderStatus.Cancelled,
            request.Reason,
            userId,
            cancellationToken);
    }

    public async Task<PaginatedResult<AdminOrderSummaryDto>> GetAdminOrdersAsync(
        PaginationQuery query,
        string? status,
        CancellationToken cancellationToken = default)
    {
        var orders = await _unitOfWork.Orders.FindAsync(o => !o.IsDeleted, cancellationToken);
        return await MapAdminOrderSummariesAsync(orders, query, status, cancellationToken);
    }

    public async Task<PaginatedResult<AdminOrderSummaryDto>> GetSellerOrdersAsync(
        Guid userId,
        PaginationQuery query,
        string? status,
        CancellationToken cancellationToken = default)
    {
        var sellers = await _unitOfWork.Sellers.FindAsync(s => s.UserId == userId && !s.IsDeleted, cancellationToken);
        var seller = sellers.FirstOrDefault()
            ?? throw new NotFoundException("Seller profile not found for current user.");

        var orders = await _unitOfWork.Orders.FindAsync(
            o => o.SellerId == seller.Id && !o.IsDeleted,
            cancellationToken);

        return await MapAdminOrderSummariesAsync(orders, query, status, cancellationToken);
    }

    public async Task<OrderDetailDto> GetAdminOrderByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await GetOrderOrThrowAsync(orderId, cancellationToken);
        return await MapOrderDetailAsync(order, cancellationToken);
    }

    public async Task<OrderDetailDto> UpdateOrderStatusAsync(
        Guid orderId,
        UpdateOrderStatusDto request,
        Guid changedByUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var order = await GetOrderOrThrowAsync(orderId, cancellationToken);

        if (!isAdmin)
        {
            var sellers = await _unitOfWork.Sellers.FindAsync(s => s.UserId == changedByUserId, cancellationToken);
            var seller = sellers.FirstOrDefault()
                ?? throw new UnauthorizedException("Seller profile required.");
            if (order.SellerId != seller.Id)
            {
                throw new NotFoundException(nameof(Order), orderId);
            }
        }

        if (!Enum.TryParse<OrderStatus>(request.Status, true, out var newStatus))
        {
            throw new BadRequestException($"Invalid status: {request.Status}");
        }

        OrderStatusTransitions.Validate(order.Status, newStatus);

        return await ApplyStatusChangeAsync(order, newStatus, request.Note, changedByUserId, cancellationToken);
    }

    private async Task<OrderDetailDto> ApplyStatusChangeAsync(
        Order order,
        OrderStatus newStatus,
        string? note,
        Guid changedByUserId,
        CancellationToken cancellationToken)
    {
        var previousStatus = order.Status;
        if (previousStatus == newStatus)
        {
            return await MapOrderDetailAsync(order, cancellationToken);
        }

        order.Status = newStatus;
        if (newStatus == OrderStatus.Shipped && !order.ShippedAt.HasValue)
        {
            order.ShippedAt = DateTime.UtcNow;
        }

        if (newStatus == OrderStatus.Delivered && !order.DeliveredAt.HasValue)
        {
            order.DeliveredAt = DateTime.UtcNow;
        }

        await _unitOfWork.Orders.UpdateAsync(order, cancellationToken);
        await RecordStatusHistoryAsync(order.Id, previousStatus, newStatus, note, changedByUserId, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _orderNotificationService.NotifyStatusChangedAsync(
            order,
            previousStatus,
            note,
            changedByUserId,
            cancellationToken);

        return await MapOrderDetailAsync(order, cancellationToken);
    }

    private async Task RecordStatusHistoryAsync(
        Guid orderId,
        OrderStatus from,
        OrderStatus to,
        string? note,
        Guid? changedByUserId,
        CancellationToken cancellationToken)
    {
        await _unitOfWork.Repository<OrderStatusHistory>().AddAsync(new OrderStatusHistory
        {
            OrderId = orderId,
            FromStatus = from,
            ToStatus = to,
            Note = note,
            ChangedByUserId = changedByUserId,
            ChangedAt = DateTime.UtcNow
        }, cancellationToken);
    }

    private async Task<PaginatedResult<OrderSummaryDto>> MapOrderSummariesAsync(
        IEnumerable<Order> orders,
        PaginationQuery query,
        CancellationToken cancellationToken)
    {
        var ordered = orders.OrderByDescending(o => o.CreatedAt).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var term = query.SearchTerm.ToLowerInvariant();
            ordered = ordered.Where(o => o.OrderNumber.ToLower().Contains(term));
        }

        var totalCount = ordered.Count();
        var page = ordered
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        var sellerIds = page.Select(o => o.SellerId).Distinct().ToList();
        var sellers = await _unitOfWork.Sellers.FindAsync(s => sellerIds.Contains(s.Id), cancellationToken);
        var sellerLookup = sellers.ToDictionary(s => s.Id, s => s.StoreName);

        var orderIds = page.Select(o => o.Id).ToList();
        var items = await _unitOfWork.Repository<OrderItem>()
            .FindAsync(i => orderIds.Contains(i.OrderId) && !i.IsDeleted, cancellationToken);
        var itemCounts = items.GroupBy(i => i.OrderId).ToDictionary(g => g.Key, g => g.Count());

        var dtos = page.Select(o => new OrderSummaryDto
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            Status = o.Status.ToString(),
            PaymentStatus = o.PaymentStatus.ToString(),
            TotalAmount = o.TotalAmount,
            ItemCount = itemCounts.GetValueOrDefault(o.Id),
            SellerName = sellerLookup.GetValueOrDefault(o.SellerId, string.Empty),
            CreatedAt = o.CreatedAt,
            DeliveredAt = o.DeliveredAt
        }).ToList();

        return PaginatedResult<OrderSummaryDto>.Create(dtos, totalCount, query.PageNumber, query.PageSize);
    }

    private async Task<PaginatedResult<AdminOrderSummaryDto>> MapAdminOrderSummariesAsync(
        IEnumerable<Order> orders,
        PaginationQuery query,
        string? status,
        CancellationToken cancellationToken)
    {
        var ordered = orders.OrderByDescending(o => o.CreatedAt).AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<OrderStatus>(status, true, out var statusFilter))
        {
            ordered = ordered.Where(o => o.Status == statusFilter);
        }

        if (!string.IsNullOrWhiteSpace(query.SearchTerm))
        {
            var term = query.SearchTerm.ToLowerInvariant();
            ordered = ordered.Where(o => o.OrderNumber.ToLower().Contains(term));
        }

        var totalCount = ordered.Count();
        var page = ordered
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToList();

        var customerIds = page.Select(o => o.CustomerId).Distinct().ToList();
        var sellerIds = page.Select(o => o.SellerId).Distinct().ToList();

        var customers = await _userLookup.GetUsersContactAsync(customerIds, cancellationToken);
        var sellers = await _unitOfWork.Sellers.FindAsync(s => sellerIds.Contains(s.Id), cancellationToken);
        var orderIds = page.Select(o => o.Id).ToList();
        var items = await _unitOfWork.Repository<OrderItem>()
            .FindAsync(i => orderIds.Contains(i.OrderId) && !i.IsDeleted, cancellationToken);
        var itemCounts = items.GroupBy(i => i.OrderId).ToDictionary(g => g.Key, g => g.Count());

        var sellerLookup = sellers.ToDictionary(s => s.Id);

        var dtos = page.Select(o =>
        {
            customers.TryGetValue(o.CustomerId, out var customer);
            sellerLookup.TryGetValue(o.SellerId, out var seller);
            return new AdminOrderSummaryDto
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber,
                Status = o.Status.ToString(),
                PaymentStatus = o.PaymentStatus.ToString(),
                CustomerEmail = customer.Email,
                CustomerName = customer.DisplayName,
                SellerName = seller?.StoreName ?? string.Empty,
                TotalAmount = o.TotalAmount,
                ItemCount = itemCounts.GetValueOrDefault(o.Id),
                CreatedAt = o.CreatedAt
            };
        }).ToList();

        return PaginatedResult<AdminOrderSummaryDto>.Create(dtos, totalCount, query.PageNumber, query.PageSize);
    }

    private async Task<OrderDetailDto> MapOrderDetailAsync(Order order, CancellationToken cancellationToken)
    {
        var sellers = await _unitOfWork.Sellers.FindAsync(s => s.Id == order.SellerId, cancellationToken);
        var sellerName = sellers.FirstOrDefault()?.StoreName ?? string.Empty;

        var items = await _unitOfWork.Repository<OrderItem>()
            .FindAsync(i => i.OrderId == order.Id && !i.IsDeleted, cancellationToken);

        var dto = _mapper.Map<OrderDetailDto>(order);
        dto.SellerName = sellerName;
        dto.Items = _mapper.Map<IReadOnlyList<OrderItemDto>>(items);
        dto.StatusHistory = await GetStatusHistoryAsync(order.Id, cancellationToken);
        return dto;
    }

    private async Task<IReadOnlyList<OrderStatusHistoryDto>> GetStatusHistoryAsync(
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var history = await _unitOfWork.Repository<OrderStatusHistory>()
            .FindAsync(h => h.OrderId == orderId && !h.IsDeleted, cancellationToken);

        return history
            .OrderBy(h => h.ChangedAt)
            .Select(h => new OrderStatusHistoryDto
            {
                Id = h.Id,
                FromStatus = h.FromStatus.ToString(),
                ToStatus = h.ToStatus.ToString(),
                Note = h.Note,
                ChangedAt = h.ChangedAt
            })
            .ToList();
    }

    private static IReadOnlyList<OrderTrackingStepDto> BuildTrackingSteps(Order order)
    {
        if (order.Status == OrderStatus.Cancelled)
        {
            return
            [
                new OrderTrackingStepDto
                {
                    Status = nameof(OrderStatus.Cancelled),
                    Label = "Cancelled",
                    IsCompleted = true,
                    IsCurrent = true,
                    CompletedAt = order.UpdatedAt ?? order.CreatedAt
                }
            ];
        }

        var currentIndex = Array.FindIndex(TrackingSteps, s => s == order.Status);
        if (currentIndex < 0 && order.Status == OrderStatus.Confirmed)
        {
            currentIndex = 0;
        }

        return TrackingSteps.Select((step, index) => new OrderTrackingStepDto
        {
            Status = step.ToString(),
            Label = step.ToString(),
            IsCompleted = index < currentIndex || (index == currentIndex && step == OrderStatus.Delivered),
            IsCurrent = index == currentIndex,
            CompletedAt = step switch
            {
                OrderStatus.Shipped => order.ShippedAt,
                OrderStatus.Delivered => order.DeliveredAt,
                OrderStatus.Pending when index == 0 => order.CreatedAt,
                _ => index < currentIndex ? order.UpdatedAt : null
            }
        }).ToList();
    }

    private async Task<Order> GetOrderOrThrowAsync(Guid orderId, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Orders.GetByIdAsync(orderId, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), orderId);
    }
}
