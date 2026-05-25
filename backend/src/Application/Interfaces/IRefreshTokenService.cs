using MultiVendorECommerce.Domain.Entities;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IRefreshTokenService
{
    Task<(RefreshToken Entity, string RawToken)> CreateAsync(Guid userId, string? ipAddress, CancellationToken cancellationToken = default);
    Task<RefreshToken?> GetActiveByTokenAsync(string rawToken, CancellationToken cancellationToken = default);
    Task RevokeAsync(RefreshToken token, string? ipAddress, string? replacedByHash = null, CancellationToken cancellationToken = default);
    Task RevokeAllForUserAsync(Guid userId, string? ipAddress, CancellationToken cancellationToken = default);
    string HashToken(string token);
    string GenerateSecureToken();
}
