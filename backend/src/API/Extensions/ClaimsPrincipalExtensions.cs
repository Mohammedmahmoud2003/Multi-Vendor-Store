using System.Security.Claims;
using MultiVendorECommerce.Application.Exceptions;

namespace MultiVendorECommerce.API.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(id, out var userId))
        {
            throw new UnauthorizedException("Invalid user context.");
        }

        return userId;
    }
}
