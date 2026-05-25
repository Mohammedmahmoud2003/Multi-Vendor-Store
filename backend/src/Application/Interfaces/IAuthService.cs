using MultiVendorECommerce.Application.DTOs.Auth;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto request, CancellationToken cancellationToken = default);
    Task RevokeTokenAsync(Guid userId, RevokeTokenRequestDto request, string? ipAddress, CancellationToken cancellationToken = default);
    Task<MessageResponseDto> ForgotPasswordAsync(ForgotPasswordRequestDto request, CancellationToken cancellationToken = default);
    Task<MessageResponseDto> ResetPasswordAsync(ResetPasswordRequestDto request, CancellationToken cancellationToken = default);
    Task<MessageResponseDto> ConfirmEmailAsync(ConfirmEmailRequestDto request, CancellationToken cancellationToken = default);
    Task<MessageResponseDto> ResendConfirmationAsync(ResendConfirmationRequestDto request, CancellationToken cancellationToken = default);
}
