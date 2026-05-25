using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.Application.DTOs.Coupons;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Controllers;

public class CouponsController : ApiControllerBase
{
    private readonly ICouponService _couponService;

    public CouponsController(ICouponService couponService)
    {
        _couponService = couponService;
    }

    [HttpPost("validate")]
    [AllowAnonymous]
    public async Task<IActionResult> Validate(
        [FromBody] ValidateCouponDto request,
        CancellationToken cancellationToken)
    {
        var result = await _couponService.ValidateAsync(request, cancellationToken);
        return OkResponse(result);
    }
}
