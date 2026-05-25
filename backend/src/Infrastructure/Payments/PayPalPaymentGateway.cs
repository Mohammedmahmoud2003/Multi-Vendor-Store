using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MultiVendorECommerce.Application.DTOs.Payments;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Application.Settings;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Infrastructure.Payments;

public class PayPalPaymentGateway : IPayPalPaymentGateway
{
    private readonly PaymentSettings _settings;
    private readonly IPaymentWebhookHandler _webhookHandler;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<PayPalPaymentGateway> _logger;
    private string? _accessToken;
    private DateTime _tokenExpiresAt = DateTime.MinValue;

    public PayPalPaymentGateway(
        IOptions<PaymentSettings> settings,
        IPaymentWebhookHandler webhookHandler,
        IHttpClientFactory httpClientFactory,
        ILogger<PayPalPaymentGateway> logger)
    {
        _settings = settings.Value;
        _webhookHandler = webhookHandler;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public bool IsConfigured =>
        !string.IsNullOrWhiteSpace(_settings.PayPal.ClientId) &&
        !string.IsNullOrWhiteSpace(_settings.PayPal.ClientSecret);

    private bool UseMock => _settings.UseMockPayments || !IsConfigured;

    private string BaseUrl => _settings.PayPal.Mode.Equals("live", StringComparison.OrdinalIgnoreCase)
        ? "https://api-m.paypal.com"
        : "https://api-m.sandbox.paypal.com";

    public async Task<PayPalOrderResponseDto> CreateOrderAsync(
        decimal amount,
        string currency,
        Guid checkoutGroupId,
        IReadOnlyList<Guid> orderIds,
        string returnUrl,
        string cancelUrl,
        CancellationToken cancellationToken = default)
    {
        if (UseMock)
        {
            var mockId = $"mock_paypal_{checkoutGroupId:N}";
            return new PayPalOrderResponseDto
            {
                PayPalOrderId = mockId,
                ApprovalUrl = $"{returnUrl}&token={mockId}",
                Amount = amount,
                Currency = currency.ToUpperInvariant(),
                IsMock = true
            };
        }

        var token = await GetAccessTokenAsync(cancellationToken);
        var client = CreateClient(token);

        var payload = new
        {
            intent = "CAPTURE",
            purchase_units = new[]
            {
                new
                {
                    custom_id = checkoutGroupId.ToString(),
                    amount = new
                    {
                        currency_code = currency.ToUpperInvariant(),
                        value = amount.ToString("F2", System.Globalization.CultureInfo.InvariantCulture)
                    }
                }
            },
            application_context = new
            {
                return_url = returnUrl,
                cancel_url = cancelUrl,
                brand_name = "Multi-Vendor Store",
                user_action = "PAY_NOW"
            }
        };

        using var response = await client.PostAsJsonAsync("/v2/checkout/orders", payload, cancellationToken);
        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("PayPal create order failed: {Body}", body);
            throw new InvalidOperationException("Failed to create PayPal order.");
        }

        using var doc = JsonDocument.Parse(body);
        var id = doc.RootElement.GetProperty("id").GetString() ?? string.Empty;
        string? approveUrl = null;
        if (doc.RootElement.TryGetProperty("links", out var links))
        {
            foreach (var link in links.EnumerateArray())
            {
                if (link.GetProperty("rel").GetString() == "approve")
                {
                    approveUrl = link.GetProperty("href").GetString();
                    break;
                }
            }
        }

        return new PayPalOrderResponseDto
        {
            PayPalOrderId = id,
            ApprovalUrl = approveUrl,
            Amount = amount,
            Currency = currency.ToUpperInvariant(),
            IsMock = false
        };
    }

    public async Task<bool> CaptureOrderAsync(string payPalOrderId, CancellationToken cancellationToken = default)
    {
        if (payPalOrderId.StartsWith("mock_paypal_", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (UseMock)
        {
            return false;
        }

        var token = await GetAccessTokenAsync(cancellationToken);
        var client = CreateClient(token);
        using var response = await client.PostAsync(
            $"/v2/checkout/orders/{payPalOrderId}/capture",
            new StringContent("{}", Encoding.UTF8, "application/json"),
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);
            _logger.LogError("PayPal capture failed: {Body}", body);
            return false;
        }

        return true;
    }

    public async Task<string> RefundCaptureAsync(
        string captureId,
        decimal? amount,
        string currency,
        CancellationToken cancellationToken = default)
    {
        if (captureId.StartsWith("mock_", StringComparison.OrdinalIgnoreCase))
        {
            return $"mock_paypal_refund_{Guid.NewGuid():N}";
        }

        if (UseMock)
        {
            return string.Empty;
        }

        var token = await GetAccessTokenAsync(cancellationToken);
        var client = CreateClient(token);
        object payload = amount.HasValue
            ? new { amount = new { value = amount.Value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture), currency_code = currency.ToUpperInvariant() } }
            : new { };

        using var response = await client.PostAsJsonAsync(
            $"/v2/payments/captures/{captureId}/refund",
            payload,
            cancellationToken);

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("PayPal refund failed: {Body}", body);
            throw new InvalidOperationException("PayPal refund failed.");
        }

        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("id").GetString() ?? string.Empty;
    }

    public async Task ProcessWebhookAsync(string json, CancellationToken cancellationToken = default)
    {
        if (UseMock)
        {
            return;
        }

        try
        {
            using var doc = JsonDocument.Parse(json);
            var eventType = doc.RootElement.GetProperty("event_type").GetString();
            if (eventType is "CHECKOUT.ORDER.APPROVED" or "PAYMENT.CAPTURE.COMPLETED")
            {
                var resource = doc.RootElement.GetProperty("resource");
                var customId = resource.TryGetProperty("custom_id", out var c)
                    ? c.GetString()
                    : resource.GetProperty("purchase_units")[0].GetProperty("custom_id").GetString();

                if (Guid.TryParse(customId, out var groupId))
                {
                    var txnId = resource.TryGetProperty("id", out var id)
                        ? id.GetString() ?? string.Empty
                        : string.Empty;
                    await _webhookHandler.OnPaymentSucceededAsync(
                        groupId,
                        txnId,
                        PaymentMethod.PayPal,
                        cancellationToken);
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process PayPal webhook.");
        }
    }

    private async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        if (_accessToken is not null && DateTime.UtcNow < _tokenExpiresAt)
        {
            return _accessToken;
        }

        var client = _httpClientFactory.CreateClient();
        var credentials = Convert.ToBase64String(
            Encoding.UTF8.GetBytes($"{_settings.PayPal.ClientId}:{_settings.PayPal.ClientSecret}"));

        using var request = new HttpRequestMessage(HttpMethod.Post, $"{BaseUrl}/v1/oauth2/token");
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
        request.Content = new FormUrlEncodedContent(
        [
            new KeyValuePair<string, string>("grant_type", "client_credentials")
        ]);

        using var response = await client.SendAsync(request, cancellationToken);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(cancellationToken));
        _accessToken = doc.RootElement.GetProperty("access_token").GetString()!;
        var expiresIn = doc.RootElement.GetProperty("expires_in").GetInt32();
        _tokenExpiresAt = DateTime.UtcNow.AddSeconds(expiresIn - 60);
        return _accessToken;
    }

    private HttpClient CreateClient(string token)
    {
        var client = _httpClientFactory.CreateClient(nameof(PayPalPaymentGateway));
        client.BaseAddress = new Uri(BaseUrl);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return client;
    }
}
