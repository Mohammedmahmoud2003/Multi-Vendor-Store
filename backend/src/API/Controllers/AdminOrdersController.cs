using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Orders;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.API.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/orders")]
public class AdminOrdersController : ApiControllerBase
{
    private readonly IOrderService _orderService;

    public AdminOrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationQuery query,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.GetAdminOrdersAsync(query, status, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _orderService.GetAdminOrderByIdAsync(id, cancellationToken);
        return OkResponse(result);
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid id,
        [FromBody] UpdateOrderStatusDto request,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.UpdateOrderStatusAsync(
            id,
            request,
            User.GetUserId(),
            isAdmin: true,
            cancellationToken);
        return OkResponse(result, "Order status updated.");
    }
}
