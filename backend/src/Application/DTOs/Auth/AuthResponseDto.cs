namespace MultiVendorECommerce.Application.DTOs.Auth;

public class AuthResponseDto
{
    public Guid UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime AccessTokenExpiresAt { get; set; }
    public DateTime RefreshTokenExpiresAt { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool RequiresEmailConfirmation { get; set; }
    public IEnumerable<string> Roles { get; set; } = [];

    /// <summary>Backward-compatible alias.</summary>
    public string Token
    {
        get => AccessToken;
        set => AccessToken = value;
    }

    public DateTime ExpiresAt
    {
        get => AccessTokenExpiresAt;
        set => AccessTokenExpiresAt = value;
    }
}
