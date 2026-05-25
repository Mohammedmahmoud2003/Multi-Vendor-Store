using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Orders;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Controllers;

[Authorize]
public class OrdersController : ApiControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMyOrders(
        [FromQuery] PaginationQuery query,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.GetMyOrdersAsync(User.GetUserId(), query, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _orderService.GetOrderByIdAsync(User.GetUserId(), id, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}/track")]
    public async Task<IActionResult> Track(Guid id, CancellationToken cancellationToken)
    {
        var result = await _orderService.TrackOrderAsync(User.GetUserId(), id, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(
        Guid id,
        [FromBody] CancelOrderDto? request,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.CancelOrderAsync(
            User.GetUserId(),
            id,
            request ?? new CancelOrderDto(),
            cancellationToken);
        return OkResponse(result, "Order cancelled.");
    }
}
