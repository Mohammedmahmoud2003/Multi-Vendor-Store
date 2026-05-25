using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.Application.Common;

namespace MultiVendorECommerce.API.Controllers;

[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() =>
        Ok(ApiResponse<object>.Ok(new
        {
            Status = "Healthy",
            Timestamp = DateTime.UtcNow,
            Service = "MultiVendorECommerce.API"
        }));
}
