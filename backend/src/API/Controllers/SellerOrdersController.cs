using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Orders;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.API.Controllers;

[Authorize(Roles = $"{UserRoles.Seller},{UserRoles.Vendor},{UserRoles.Admin}")]
[Route("api/seller/orders")]
public class SellerOrdersController : ApiControllerBase
{
    private readonly IOrderService _orderService;

    public SellerOrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetMySellerOrders(
        [FromQuery] PaginationQuery query,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _orderService.GetSellerOrdersAsync(User.GetUserId(), query, status, cancellationToken);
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
        var isAdmin = User.IsInRole(UserRoles.Admin);
        var result = await _orderService.UpdateOrderStatusAsync(
            id,
            request,
            User.GetUserId(),
            isAdmin,
            cancellationToken);
        return OkResponse(result, "Order status updated.");
    }
}
