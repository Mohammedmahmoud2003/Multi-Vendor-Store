using Microsoft.Extensions.Options;
using MultiVendorECommerce.Application.DTOs.Orders;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Application.Settings;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Domain.Interfaces;
using MultiVendorECommerce.Application.Email;

namespace MultiVendorECommerce.Application.Services;

public class OrderNotificationService : IOrderNotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmailService _emailService;
    private readonly IOrderNotifier _orderNotifier;
    private readonly IUserLookupService _userLookup;
    private readonly OrderNotificationSettings _settings;

    public OrderNotificationService(
        IUnitOfWork unitOfWork,
        IEmailService emailService,
        IOrderNotifier orderNotifier,
        IUserLookupService userLookup,
        IOptions<OrderNotificationSettings> settings)
    {
        _unitOfWork = unitOfWork;
        _emailService = emailService;
        _orderNotifier = orderNotifier;
        _userLookup = userLookup;
        _settings = settings.Value;
    }

    public async Task NotifyOrderPlacedAsync(Order order, CancellationToken cancellationToken = default)
    {
        var customer = await GetCustomerAsync(order.CustomerId, cancellationToken);
        var seller = await GetSellerAsync(order.SellerId, cancellationToken);
        var trackUrl = $"{_settings.FrontendBaseUrl.TrimEnd('/')}/account/orders";

        await CreateInAppNotificationAsync(
            order.CustomerId,
            "Order placed",
            $"Order {order.OrderNumber} has been placed successfully.",
            order.Id,
            cancellationToken);

        if (!string.IsNullOrWhiteSpace(customer.Email))
        {
            var html = OrderEmailTemplates.OrderPlaced(
                order,
                customer.DisplayName,
                seller.StoreName,
                trackUrl);
            await _emailService.SendEmailAsync(
                customer.Email,
                $"Order confirmed — {order.OrderNumber}",
                html,
                cancellationToken);
        }

        await _orderNotifier.NotifyOrderUpdatedAsync(new OrderRealtimeUpdateDto
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status.ToString(),
            Message = "Your order has been placed.",
            CustomerId = order.CustomerId,
            SellerUserId = seller.UserId
        }, cancellationToken);
    }

    public async Task NotifyStatusChangedAsync(
        Order order,
        OrderStatus previousStatus,
        string? note,
        Guid? changedByUserId,
        CancellationToken cancellationToken = default)
    {
        var customer = await GetCustomerAsync(order.CustomerId, cancellationToken);
        var seller = await GetSellerAsync(order.SellerId, cancellationToken);
        var trackUrl = $"{_settings.FrontendBaseUrl.TrimEnd('/')}/orders/track/{order.Id}";

        var title = order.Status == OrderStatus.Cancelled
            ? "Order cancelled"
            : $"Order {order.OrderNumber} — {order.Status}";

        var message = order.Status == OrderStatus.Cancelled
            ? $"Order {order.OrderNumber} was cancelled."
            : $"Order {order.OrderNumber} is now {order.Status}.";

        await CreateInAppNotificationAsync(order.CustomerId, title, message, order.Id, cancellationToken);

        if (!string.IsNullOrWhiteSpace(customer.Email))
        {
            var html = order.Status == OrderStatus.Cancelled
                ? OrderEmailTemplates.OrderCancelled(order, customer.DisplayName, note)
                : OrderEmailTemplates.StatusChanged(order, previousStatus, customer.DisplayName, trackUrl);

            await _emailService.SendEmailAsync(customer.Email, title, html, cancellationToken);
        }

        await _orderNotifier.NotifyOrderUpdatedAsync(new OrderRealtimeUpdateDto
        {
            OrderId = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status.ToString(),
            Message = message,
            CustomerId = order.CustomerId,
            SellerUserId = seller.UserId
        }, cancellationToken);
    }

    private async Task CreateInAppNotificationAsync(
        Guid userId,
        string title,
        string message,
        Guid orderId,
        CancellationToken cancellationToken)
    {
        await _unitOfWork.Notifications.AddAsync(new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = NotificationType.Order,
            RelatedEntityId = orderId,
            RelatedEntityType = nameof(Order)
        }, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private Task<(string Email, string DisplayName)> GetCustomerAsync(
        Guid customerId,
        CancellationToken cancellationToken) =>
        _userLookup.GetUserContactAsync(customerId, cancellationToken);

    private async Task<Seller> GetSellerAsync(Guid sellerId, CancellationToken cancellationToken)
    {
        var sellers = await _unitOfWork.Sellers.FindAsync(s => s.Id == sellerId, cancellationToken);
        return sellers.FirstOrDefault() ?? new Seller { StoreName = "Store" };
    }
}
