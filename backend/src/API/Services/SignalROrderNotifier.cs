using Microsoft.AspNetCore.SignalR;
using MultiVendorECommerce.API.Hubs;
using MultiVendorECommerce.Application.DTOs.Orders;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Services;

public class SignalROrderNotifier : IOrderNotifier
{
    private readonly IHubContext<OrderHub> _hubContext;

    public SignalROrderNotifier(IHubContext<OrderHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyOrderUpdatedAsync(
        OrderRealtimeUpdateDto update,
        CancellationToken cancellationToken = default)
    {
        await _hubContext.Clients
            .Group(OrderHub.UserGroup(update.CustomerId))
            .SendAsync("OrderUpdated", update, cancellationToken);

        await _hubContext.Clients
            .Group(OrderHub.OrderGroup(update.OrderId))
            .SendAsync("OrderUpdated", update, cancellationToken);

        if (update.SellerUserId.HasValue)
        {
            await _hubContext.Clients
                .Group(OrderHub.UserGroup(update.SellerUserId.Value))
                .SendAsync("OrderUpdated", update, cancellationToken);
        }
    }
}
