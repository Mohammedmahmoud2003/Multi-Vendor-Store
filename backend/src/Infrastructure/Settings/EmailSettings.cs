namespace MultiVendorECommerce.Infrastructure.Settings;

public class EmailSettings
{
    public const string SectionName = "EmailSettings";
    public string FromEmail { get; set; } = "noreply@marketplace.local";
    public string FromName { get; set; } = "Multi-Vendor Store";
    public string SmtpHost { get; set; } = "localhost";
    public int SmtpPort { get; set; } = 587;
    public string? SmtpUsername { get; set; }
    public string? SmtpPassword { get; set; }
    public bool UseSsl { get; set; } = true;
    public bool UseDevelopmentMode { get; set; } = true;
}
