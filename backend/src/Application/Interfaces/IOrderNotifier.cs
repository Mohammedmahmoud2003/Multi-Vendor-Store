using MultiVendorECommerce.Application.DTOs.Orders;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IOrderNotifier
{
    Task NotifyOrderUpdatedAsync(OrderRealtimeUpdateDto update, CancellationToken cancellationToken = default);
}
