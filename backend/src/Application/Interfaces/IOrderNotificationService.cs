using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IOrderNotificationService
{
    Task NotifyOrderPlacedAsync(Order order, CancellationToken cancellationToken = default);

    Task NotifyStatusChangedAsync(
        Order order,
        OrderStatus previousStatus,
        string? note,
        Guid? changedByUserId,
        CancellationToken cancellationToken = default);
}
