using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Coupons;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.API.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/coupons")]
public class AdminCouponsController : ApiControllerBase
{
    private readonly IAdminCouponService _couponService;

    public AdminCouponsController(IAdminCouponService couponService)
    {
        _couponService = couponService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationQuery query,
        [FromQuery] bool? isActive,
        CancellationToken cancellationToken)
    {
        var result = await _couponService.GetCouponsAsync(query, isActive, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _couponService.GetByIdAsync(id, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateCouponDto dto, CancellationToken cancellationToken)
    {
        var result = await _couponService.CreateAsync(dto, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateCouponDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _couponService.UpdateAsync(id, dto, cancellationToken);
        return OkResponse(result, "Coupon updated.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _couponService.DeleteAsync(id, cancellationToken);
        return OkResponse<object?>(null, "Coupon deleted.");
    }
}
