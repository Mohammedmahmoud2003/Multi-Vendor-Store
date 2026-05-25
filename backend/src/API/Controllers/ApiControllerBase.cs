using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.Application.Common;

namespace MultiVendorECommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult OkResponse<T>(T data, string message = "Request completed successfully.") =>
        Ok(ApiResponse<T>.Ok(data, message));

    protected IActionResult CreatedResponse<T>(string actionName, object routeValues, T data) =>
        CreatedAtAction(actionName, routeValues, ApiResponse<T>.Ok(data, "Resource created successfully."));

    protected IActionResult FailResponse(string message, int statusCode = 400) =>
        StatusCode(statusCode, ApiResponse.Fail(message));
}
