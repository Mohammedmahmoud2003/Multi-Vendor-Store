namespace MultiVendorECommerce.Infrastructure.Settings;

public class JwtSettings
{
    public const string SectionName = "JwtSettings";
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int AccessTokenExpirationMinutes { get; set; } = 15;
    public int RefreshTokenExpirationDays { get; set; } = 7;

    /// <summary>Backward-compatible.</summary>
    public int ExpirationInHours
    {
        get => Math.Max(1, AccessTokenExpirationMinutes / 60);
        set => AccessTokenExpirationMinutes = value * 60;
    }
}
