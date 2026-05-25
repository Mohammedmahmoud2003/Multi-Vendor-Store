namespace MultiVendorECommerce.Infrastructure.Settings;

public class AppSettings
{
    public const string SectionName = "AppSettings";
    public string FrontendBaseUrl { get; set; } = "http://localhost:4200";
    public bool RequireConfirmedEmail { get; set; }
}
