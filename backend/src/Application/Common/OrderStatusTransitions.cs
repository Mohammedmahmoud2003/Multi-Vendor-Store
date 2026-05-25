using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Application.Common;

public static class OrderStatusTransitions
{
    private static readonly Dictionary<OrderStatus, HashSet<OrderStatus>> Allowed = new()
    {
        [OrderStatus.Pending] = [OrderStatus.Processing, OrderStatus.Confirmed, OrderStatus.Cancelled],
        [OrderStatus.Confirmed] = [OrderStatus.Processing, OrderStatus.Cancelled],
        [OrderStatus.Processing] = [OrderStatus.Shipped, OrderStatus.Cancelled],
        [OrderStatus.Shipped] = [OrderStatus.Delivered],
        [OrderStatus.Delivered] = [],
        [OrderStatus.Cancelled] = [],
        [OrderStatus.Refunded] = []
    };

    public static void Validate(OrderStatus current, OrderStatus next)
    {
        if (!Allowed.TryGetValue(current, out var targets) || !targets.Contains(next))
        {
            throw new BadRequestException($"Cannot change order status from {current} to {next}.");
        }
    }

    public static bool CanCancel(OrderStatus status) =>
        status is OrderStatus.Pending or OrderStatus.Confirmed or OrderStatus.Processing;
}
