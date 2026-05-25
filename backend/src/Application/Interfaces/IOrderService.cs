using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Orders;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IOrderService
{
    Task<PaginatedResult<OrderSummaryDto>> GetMyOrdersAsync(
        Guid userId,
        PaginationQuery query,
        CancellationToken cancellationToken = default);

    Task<OrderDetailDto> GetOrderByIdAsync(
        Guid userId,
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<OrderTrackingDto> TrackOrderAsync(
        Guid userId,
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<OrderDetailDto> CancelOrderAsync(
        Guid userId,
        Guid orderId,
        CancelOrderDto request,
        CancellationToken cancellationToken = default);

    Task<PaginatedResult<AdminOrderSummaryDto>> GetAdminOrdersAsync(
        PaginationQuery query,
        string? status,
        CancellationToken cancellationToken = default);

    Task<PaginatedResult<AdminOrderSummaryDto>> GetSellerOrdersAsync(
        Guid userId,
        PaginationQuery query,
        string? status,
        CancellationToken cancellationToken = default);

    Task<OrderDetailDto> GetAdminOrderByIdAsync(
        Guid orderId,
        CancellationToken cancellationToken = default);

    Task<OrderDetailDto> UpdateOrderStatusAsync(
        Guid orderId,
        UpdateOrderStatusDto request,
        Guid changedByUserId,
        bool isAdmin,
        CancellationToken cancellationToken = default);
}
