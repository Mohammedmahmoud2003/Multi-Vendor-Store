using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.API.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/analytics")]
public class AdminAnalyticsController : ApiControllerBase
{
    private readonly IAdminAnalyticsService _analyticsService;

    public AdminAnalyticsController(IAdminAnalyticsService analyticsService)
    {
        _analyticsService = analyticsService;
    }

    [HttpGet("overview")]
    public async Task<IActionResult> GetOverview(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken cancellationToken)
    {
        var result = await _analyticsService.GetOverviewAsync(from, to, cancellationToken);
        return OkResponse(result);
    }
}
