namespace MultiVendorECommerce.Application.Settings;

public class OrderNotificationSettings
{
    public const string SectionName = "AppSettings";
    public string FrontendBaseUrl { get; set; } = "http://localhost:4200";
}
