namespace MultiVendorECommerce.Application.Settings;

public class PaymentSettings
{
    public const string SectionName = "Payments";

    public bool UseMockPayments { get; set; } = true;
    public string Currency { get; set; } = "usd";
    public string FrontendBaseUrl { get; set; } = "http://localhost:4200";
    public StripeSettings Stripe { get; set; } = new();
    public PayPalSettings PayPal { get; set; } = new();
}

public class StripeSettings
{
    public string SecretKey { get; set; } = string.Empty;
    public string PublishableKey { get; set; } = string.Empty;
    public string WebhookSecret { get; set; } = string.Empty;
}

public class PayPalSettings
{
    public string ClientId { get; set; } = string.Empty;
    public string ClientSecret { get; set; } = string.Empty;
    public string Mode { get; set; } = "sandbox";
    public string WebhookId { get; set; } = string.Empty;
}
