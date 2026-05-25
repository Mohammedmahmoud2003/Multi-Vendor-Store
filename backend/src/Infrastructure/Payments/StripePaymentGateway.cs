using System.Globalization;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MultiVendorECommerce.Application.DTOs.Payments;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Application.Settings;
using DomainPaymentMethod = MultiVendorECommerce.Domain.Enums.PaymentMethod;
using Stripe;
using Stripe.Checkout;

namespace MultiVendorECommerce.Infrastructure.Payments;

public class StripePaymentGateway : IStripePaymentGateway
{
    private readonly PaymentSettings _settings;
    private readonly IPaymentWebhookHandler _webhookHandler;
    private readonly ILogger<StripePaymentGateway> _logger;

    public StripePaymentGateway(
        IOptions<PaymentSettings> settings,
        IPaymentWebhookHandler webhookHandler,
        ILogger<StripePaymentGateway> logger)
    {
        _settings = settings.Value;
        _webhookHandler = webhookHandler;
        _logger = logger;
        if (IsConfigured)
        {
            StripeConfiguration.ApiKey = _settings.Stripe.SecretKey;
        }
    }

    public bool IsConfigured => !string.IsNullOrWhiteSpace(_settings.Stripe.SecretKey);

    private bool UseMock => _settings.UseMockPayments || !IsConfigured;

    public async Task<StripePaymentIntentResponseDto> CreatePaymentIntentAsync(
        decimal amount,
        string currency,
        Guid checkoutGroupId,
        IReadOnlyList<Guid> orderIds,
        string? customerEmail,
        CancellationToken cancellationToken = default)
    {
        if (UseMock)
        {
            return CreateMockIntent(amount, currency);
        }

        var service = new PaymentIntentService();
        var options = new PaymentIntentCreateOptions
        {
            Amount = ToStripeAmount(amount),
            Currency = currency.ToLowerInvariant(),
            AutomaticPaymentMethods = new PaymentIntentAutomaticPaymentMethodsOptions { Enabled = true },
            Metadata = BuildMetadata(checkoutGroupId, orderIds),
            ReceiptEmail = customerEmail
        };

        var intent = await service.CreateAsync(options, cancellationToken: cancellationToken);
        return new StripePaymentIntentResponseDto
        {
            PaymentIntentId = intent.Id,
            ClientSecret = intent.ClientSecret ?? string.Empty,
            Amount = amount,
            Currency = currency,
            IsMock = false
        };
    }

    public async Task<StripeCheckoutSessionResponseDto> CreateCheckoutSessionAsync(
        decimal amount,
        string currency,
        Guid checkoutGroupId,
        IReadOnlyList<Guid> orderIds,
        string successUrl,
        string cancelUrl,
        string? customerEmail,
        CancellationToken cancellationToken = default)
    {
        if (UseMock)
        {
            return new StripeCheckoutSessionResponseDto
            {
                SessionId = $"mock_cs_{checkoutGroupId:N}",
                Url = $"{successUrl}&session_id=mock&payment_intent=mock_pi_{checkoutGroupId:N}",
                IsMock = true
            };
        }

        var service = new SessionService();
        var options = new SessionCreateOptions
        {
            Mode = "payment",
            SuccessUrl = successUrl + "&session_id={CHECKOUT_SESSION_ID}",
            CancelUrl = cancelUrl,
            CustomerEmail = customerEmail,
            LineItems =
            [
                new SessionLineItemOptions
                {
                    Quantity = 1,
                    PriceData = new SessionLineItemPriceDataOptions
                    {
                        Currency = currency.ToLowerInvariant(),
                        UnitAmount = ToStripeAmount(amount),
                        ProductData = new SessionLineItemPriceDataProductDataOptions
                        {
                            Name = "MarketPlace Order"
                        }
                    }
                }
            ],
            PaymentIntentData = new SessionPaymentIntentDataOptions
            {
                Metadata = BuildMetadata(checkoutGroupId, orderIds)
            }
        };

        var session = await service.CreateAsync(options, cancellationToken: cancellationToken);
        return new StripeCheckoutSessionResponseDto
        {
            SessionId = session.Id,
            Url = session.Url ?? string.Empty,
            IsMock = false
        };
    }

    public async Task<bool> VerifyAndGetPaymentIntentStatusAsync(
        string paymentIntentId,
        CancellationToken cancellationToken = default)
    {
        if (paymentIntentId.StartsWith("mock_pi_", StringComparison.OrdinalIgnoreCase))
        {
            return true;
        }

        if (UseMock)
        {
            return false;
        }

        var service = new PaymentIntentService();
        var intent = await service.GetAsync(paymentIntentId, cancellationToken: cancellationToken);
        return intent.Status == "succeeded";
    }

    public async Task<string> RefundAsync(
        string paymentIntentId,
        decimal? amount,
        CancellationToken cancellationToken = default)
    {
        if (paymentIntentId.StartsWith("mock_", StringComparison.OrdinalIgnoreCase))
        {
            return $"mock_refund_{Guid.NewGuid():N}";
        }

        var service = new RefundService();
        var options = new RefundCreateOptions { PaymentIntent = paymentIntentId };
        if (amount.HasValue)
        {
            options.Amount = ToStripeAmount(amount.Value);
        }

        var refund = await service.CreateAsync(options, cancellationToken: cancellationToken);
        return refund.Id;
    }

    public async Task ProcessWebhookAsync(
        string json,
        string signature,
        CancellationToken cancellationToken = default)
    {
        if (!IsConfigured || string.IsNullOrWhiteSpace(_settings.Stripe.WebhookSecret))
        {
            _logger.LogWarning("Stripe webhook received but Stripe is not fully configured.");
            return;
        }

        try
        {
            var stripeEvent = EventUtility.ConstructEvent(
                json,
                signature,
                _settings.Stripe.WebhookSecret);

            switch (stripeEvent.Type)
            {
                case "payment_intent.succeeded":
                    await HandlePaymentIntentSucceededAsync(stripeEvent, cancellationToken);
                    break;
                case "payment_intent.payment_failed":
                    await HandlePaymentIntentFailedAsync(stripeEvent, cancellationToken);
                    break;
                case "checkout.session.completed":
                    await HandleCheckoutSessionCompletedAsync(stripeEvent, cancellationToken);
                    break;
            }
        }
        catch (StripeException ex)
        {
            _logger.LogError(ex, "Invalid Stripe webhook signature or payload.");
            throw;
        }
    }

    private async Task HandlePaymentIntentSucceededAsync(Event stripeEvent, CancellationToken cancellationToken)
    {
        var intent = stripeEvent.Data.Object as PaymentIntent;
        if (intent?.Metadata is null)
        {
            return;
        }

        if (!TryParseCheckoutGroup(intent.Metadata, out var groupId))
        {
            return;
        }

        await _webhookHandler.OnPaymentSucceededAsync(
            groupId,
            intent.Id,
            DomainPaymentMethod.Stripe,
            cancellationToken);
    }

    private async Task HandlePaymentIntentFailedAsync(Event stripeEvent, CancellationToken cancellationToken)
    {
        var intent = stripeEvent.Data.Object as PaymentIntent;
        if (intent?.Metadata is null || !TryParseCheckoutGroup(intent.Metadata, out var groupId))
        {
            return;
        }

        await _webhookHandler.OnPaymentFailedAsync(groupId, "Stripe payment failed.", cancellationToken);
    }

    private async Task HandleCheckoutSessionCompletedAsync(Event stripeEvent, CancellationToken cancellationToken)
    {
        var session = stripeEvent.Data.Object as Session;
        if (session?.Metadata is null || !TryParseCheckoutGroup(session.Metadata, out var groupId))
        {
            return;
        }

        var txnId = session.PaymentIntentId ?? session.Id;
        await _webhookHandler.OnPaymentSucceededAsync(groupId, txnId, DomainPaymentMethod.Stripe, cancellationToken);
    }

    private static bool TryParseCheckoutGroup(IDictionary<string, string> metadata, out Guid groupId)
    {
        groupId = Guid.Empty;
        return metadata.TryGetValue("checkout_group_id", out var raw) && Guid.TryParse(raw, out groupId);
    }

    private static Dictionary<string, string> BuildMetadata(Guid checkoutGroupId, IReadOnlyList<Guid> orderIds) =>
        new()
        {
            ["checkout_group_id"] = checkoutGroupId.ToString(),
            ["order_ids"] = string.Join(",", orderIds)
        };

    private static long ToStripeAmount(decimal amount) =>
        (long)Math.Round(amount * 100m, MidpointRounding.AwayFromZero);

    private static StripePaymentIntentResponseDto CreateMockIntent(decimal amount, string currency) =>
        new()
        {
            PaymentIntentId = $"mock_pi_{Guid.NewGuid():N}",
            ClientSecret = $"mock_secret_{Guid.NewGuid():N}",
            Amount = amount,
            Currency = currency,
            IsMock = true
        };
}
