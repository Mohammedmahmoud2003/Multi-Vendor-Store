using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Sellers;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.API.Controllers;

[Authorize(Roles = $"{UserRoles.Seller},{UserRoles.Vendor}")]
[Route("api/seller")]
public class SellerPortalController : ApiControllerBase
{
    private readonly ISellerPortalService _sellerPortalService;

    public SellerPortalController(ISellerPortalService sellerPortalService)
    {
        _sellerPortalService = sellerPortalService;
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetDashboard(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var result = await _sellerPortalService.GetDashboardAsync(User.GetUserId(), from, to, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("earnings")]
    public async Task<IActionResult> GetEarnings(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var result = await _sellerPortalService.GetEarningsAsync(User.GetUserId(), from, to, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("reports")]
    public async Task<IActionResult> GetReports(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var result = await _sellerPortalService.GetReportsAsync(User.GetUserId(), from, to, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("payouts")]
    public async Task<IActionResult> GetPayouts(
        [FromQuery] PaginationQuery query,
        [FromQuery] string? status,
        CancellationToken cancellationToken)
    {
        var result = await _sellerPortalService.GetPayoutsAsync(User.GetUserId(), query, status, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost("payouts")]
    public async Task<IActionResult> RequestPayout(
        [FromBody] CreateSellerPayoutRequestDto request,
        CancellationToken cancellationToken)
    {
        var result = await _sellerPortalService.RequestPayoutAsync(User.GetUserId(), request, cancellationToken);
        return OkResponse(result, "Payout request submitted successfully.");
    }
}

