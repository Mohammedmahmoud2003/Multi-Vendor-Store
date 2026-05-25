using MultiVendorECommerce.Domain.Entities;

namespace MultiVendorECommerce.Application.Interfaces;

public interface ITokenService
{
    Task<string> GenerateAccessTokenAsync(ApplicationUser user, IEnumerable<string> roles);
    (Guid UserId, string? Email) GetPrincipalFromExpiredToken(string accessToken);
}
