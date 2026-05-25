using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Notifications;

namespace MultiVendorECommerce.Application.Interfaces;

public interface INotificationService
{
    Task<PaginatedResult<NotificationDto>> GetMyNotificationsAsync(
        Guid userId,
        PaginationQuery query,
        CancellationToken cancellationToken = default);

    Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);

    Task MarkAsReadAsync(Guid userId, Guid notificationId, CancellationToken cancellationToken = default);

    Task MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default);
}
