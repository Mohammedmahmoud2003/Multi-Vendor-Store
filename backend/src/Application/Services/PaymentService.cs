using Microsoft.Extensions.Options;
using MultiVendorECommerce.Application.DTOs.Payments;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Application.Settings;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class PaymentService : IPaymentService, IPaymentWebhookHandler
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IStripePaymentGateway _stripe;
    private readonly IPayPalPaymentGateway _payPal;
    private readonly PaymentSettings _settings;
    public PaymentService(
        IUnitOfWork unitOfWork,
        IStripePaymentGateway stripe,
        IPayPalPaymentGateway payPal,
        IOptions<PaymentSettings> settings)
    {
        _unitOfWork = unitOfWork;
        _stripe = stripe;
        _payPal = payPal;
        _settings = settings.Value;
    }

    public PaymentConfigDto GetPublicConfig() => new()
    {
        UseMockPayments = _settings.UseMockPayments || (!_stripe.IsConfigured && !_payPal.IsConfigured),
        Currency = _settings.Currency,
        StripePublishableKey = _stripe.IsConfigured ? _settings.Stripe.PublishableKey : null,
        PayPalClientId = _payPal.IsConfigured ? _settings.PayPal.ClientId : null,
        StripeEnabled = _settings.UseMockPayments || _stripe.IsConfigured,
        PayPalEnabled = _settings.UseMockPayments || _payPal.IsConfigured
    };

    public async Task<IReadOnlyList<PaymentDto>> GetMyPaymentsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var orders = await _unitOfWork.Orders.FindAsync(
            o => o.CustomerId == userId && !o.IsDeleted,
            cancellationToken);
        var orderLookup = orders.ToDictionary(o => o.Id, o => o.OrderNumber);
        var orderIds = orderLookup.Keys.ToList();

        if (orderIds.Count == 0)
        {
            return [];
        }

        var payments = await _unitOfWork.Payments.FindAsync(
            p => orderIds.Contains(p.OrderId) && !p.IsDeleted,
            cancellationToken);

        return payments
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => MapPayment(p, orderLookup.GetValueOrDefault(p.OrderId, string.Empty)))
            .ToList();
    }

    public async Task<PaymentDto?> GetPaymentByIdAsync(
        Guid userId,
        Guid paymentId,
        CancellationToken cancellationToken = default)
    {
        var payment = await _unitOfWork.Payments.GetByIdAsync(paymentId, cancellationToken);
        if (payment is null || payment.IsDeleted)
        {
            return null;
        }

        await EnsurePaymentAccessAsync(userId, payment, cancellationToken);
        var order = await _unitOfWork.Orders.GetByIdAsync(payment.OrderId, cancellationToken);
        return MapPayment(payment, order?.OrderNumber ?? string.Empty);
    }

    public async Task<StripePaymentIntentResponseDto> CreateStripePaymentIntentAsync(
        Guid? userId,
        InitiatePaymentDto request,
        CancellationToken cancellationToken = default)
    {
        var (amount, orderIds, email) = await ResolveCheckoutGroupAsync(userId, request.CheckoutGroupId, request.CustomerEmail, cancellationToken);
        await EnsurePaymentMethodAsync(request.CheckoutGroupId, PaymentMethod.Stripe, cancellationToken);

        return await _stripe.CreatePaymentIntentAsync(
            amount,
            _settings.Currency,
            request.CheckoutGroupId,
            orderIds,
            email,
            cancellationToken);
    }

    public async Task<StripeCheckoutSessionResponseDto> CreateStripeCheckoutSessionAsync(
        Guid? userId,
        InitiatePaymentDto request,
        CancellationToken cancellationToken = default)
    {
        var (amount, orderIds, email) = await ResolveCheckoutGroupAsync(userId, request.CheckoutGroupId, request.CustomerEmail, cancellationToken);
        await EnsurePaymentMethodAsync(request.CheckoutGroupId, PaymentMethod.Stripe, cancellationToken);

        var baseUrl = _settings.FrontendBaseUrl.TrimEnd('/');
        return await _stripe.CreateCheckoutSessionAsync(
            amount,
            _settings.Currency,
            request.CheckoutGroupId,
            orderIds,
            $"{baseUrl}/checkout/payment/success?group={request.CheckoutGroupId}",
            $"{baseUrl}/checkout/payment?group={request.CheckoutGroupId}&cancelled=1",
            email,
            cancellationToken);
    }

    public async Task<PaymentConfirmationResultDto> ConfirmStripePaymentAsync(
        Guid? userId,
        ConfirmStripePaymentDto request,
        CancellationToken cancellationToken = default)
    {
        await EnsureCheckoutGroupAccessAsync(userId, request.CheckoutGroupId, cancellationToken);

        var succeeded = await _stripe.VerifyAndGetPaymentIntentStatusAsync(request.PaymentIntentId, cancellationToken);
        if (!succeeded)
        {
            await MarkCheckoutFailedAsync(request.CheckoutGroupId, "Stripe payment was not completed.", cancellationToken);
            throw new BadRequestException("Payment was not completed. Please try again.");
        }

        return await MarkCheckoutCapturedAsync(
            request.CheckoutGroupId,
            request.PaymentIntentId,
            PaymentMethod.Stripe,
            cancellationToken);
    }

    public async Task<PayPalOrderResponseDto> CreatePayPalOrderAsync(
        Guid? userId,
        InitiatePaymentDto request,
        CancellationToken cancellationToken = default)
    {
        var (amount, orderIds, _) = await ResolveCheckoutGroupAsync(userId, request.CheckoutGroupId, request.CustomerEmail, cancellationToken);
        await EnsurePaymentMethodAsync(request.CheckoutGroupId, PaymentMethod.PayPal, cancellationToken);

        var baseUrl = _settings.FrontendBaseUrl.TrimEnd('/');
        var response = await _payPal.CreateOrderAsync(
            amount,
            _settings.Currency,
            request.CheckoutGroupId,
            orderIds,
            $"{baseUrl}/checkout/payment/success?group={request.CheckoutGroupId}&provider=paypal",
            $"{baseUrl}/checkout/payment?group={request.CheckoutGroupId}&cancelled=1",
            cancellationToken);

        await SetProviderSessionAsync(request.CheckoutGroupId, response.PayPalOrderId, cancellationToken);
        return response;
    }

    public async Task<PaymentConfirmationResultDto> CapturePayPalOrderAsync(
        Guid? userId,
        CapturePayPalOrderDto request,
        CancellationToken cancellationToken = default)
    {
        await EnsureCheckoutGroupAccessAsync(userId, request.CheckoutGroupId, cancellationToken);

        var captured = await _payPal.CaptureOrderAsync(request.PayPalOrderId, cancellationToken);
        if (!captured)
        {
            await MarkCheckoutFailedAsync(request.CheckoutGroupId, "PayPal capture failed.", cancellationToken);
            throw new BadRequestException("PayPal payment could not be captured.");
        }

        return await MarkCheckoutCapturedAsync(
            request.CheckoutGroupId,
            request.PayPalOrderId,
            PaymentMethod.PayPal,
            cancellationToken);
    }

    public async Task<RefundResultDto> RefundPaymentAsync(
        Guid adminUserId,
        Guid paymentId,
        RefundPaymentDto request,
        CancellationToken cancellationToken = default)
    {
        _ = adminUserId;
        var payment = await _unitOfWork.Payments.GetByIdAsync(paymentId, cancellationToken)
            ?? throw new NotFoundException(nameof(Payment), paymentId);

        if (payment.Status != PaymentStatus.Captured)
        {
            throw new BadRequestException("Only captured payments can be refunded.");
        }

        var refundAmount = request.Amount ?? (payment.Amount - payment.RefundedAmount);
        if (refundAmount <= 0 || refundAmount > payment.Amount - payment.RefundedAmount)
        {
            throw new BadRequestException("Invalid refund amount.");
        }

        string? refundTxnId = null;
        if (!string.IsNullOrEmpty(payment.TransactionId))
        {
            refundTxnId = payment.Method switch
            {
                PaymentMethod.Stripe => await _stripe.RefundAsync(payment.TransactionId, refundAmount, cancellationToken),
                PaymentMethod.PayPal => await _payPal.RefundCaptureAsync(payment.TransactionId, refundAmount, payment.Currency, cancellationToken),
                _ => null
            };
        }

        payment.RefundedAmount += refundAmount;
        payment.RefundedAt = DateTime.UtcNow;
        payment.Status = payment.RefundedAmount >= payment.Amount
            ? PaymentStatus.Refunded
            : PaymentStatus.Captured;
        payment.GatewayResponse = $"{{\"refund\":\"{refundTxnId}\",\"reason\":\"{request.Reason}\"}}";

        await _unitOfWork.Payments.UpdateAsync(payment, cancellationToken);

        var order = await _unitOfWork.Orders.GetByIdAsync(payment.OrderId, cancellationToken);
        if (order is not null && payment.Status == PaymentStatus.Refunded)
        {
            order.PaymentStatus = PaymentStatus.Refunded;
            await _unitOfWork.Orders.UpdateAsync(order, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new RefundResultDto
        {
            PaymentId = payment.Id,
            RefundedAmount = refundAmount,
            Status = payment.Status.ToString(),
            RefundTransactionId = refundTxnId,
            Message = "Refund processed successfully."
        };
    }

    public Task HandleStripeWebhookAsync(string json, string signatureHeader, CancellationToken cancellationToken = default) =>
        _stripe.ProcessWebhookAsync(json, signatureHeader, cancellationToken);

    public Task HandlePayPalWebhookAsync(string json, CancellationToken cancellationToken = default) =>
        _payPal.ProcessWebhookAsync(json, cancellationToken);

    public async Task OnPaymentSucceededAsync(
        Guid checkoutGroupId,
        string transactionId,
        PaymentMethod method,
        CancellationToken cancellationToken = default) =>
        await MarkCheckoutCapturedAsync(checkoutGroupId, transactionId, method, cancellationToken);

    public async Task OnPaymentFailedAsync(
        Guid checkoutGroupId,
        string reason,
        CancellationToken cancellationToken = default) =>
        await MarkCheckoutFailedAsync(checkoutGroupId, reason, cancellationToken);

    private async Task<(decimal Amount, IReadOnlyList<Guid> OrderIds, string? Email)> ResolveCheckoutGroupAsync(
        Guid? userId,
        Guid checkoutGroupId,
        string? customerEmail,
        CancellationToken cancellationToken)
    {
        var payments = await GetPaymentsByGroupAsync(checkoutGroupId, cancellationToken);
        if (payments.Count == 0)
        {
            throw new NotFoundException("Checkout", checkoutGroupId);
        }

        if (payments.All(p => p.Status == PaymentStatus.Captured))
        {
            throw new BadRequestException("This checkout has already been paid.");
        }

        await EnsureCheckoutGroupAccessAsync(userId, checkoutGroupId, cancellationToken);

        var orderIds = payments.Select(p => p.OrderId).Distinct().ToList();
        var amount = payments.Sum(p => p.Amount);
        return (amount, orderIds, customerEmail);
    }

    private async Task EnsureCheckoutGroupAccessAsync(
        Guid? userId,
        Guid checkoutGroupId,
        CancellationToken cancellationToken)
    {
        if (!userId.HasValue)
        {
            return;
        }

        var payments = await GetPaymentsByGroupAsync(checkoutGroupId, cancellationToken);
        foreach (var payment in payments)
        {
            await EnsurePaymentAccessAsync(userId.Value, payment, cancellationToken);
        }
    }

    private async Task EnsurePaymentAccessAsync(
        Guid userId,
        Payment payment,
        CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(payment.OrderId, cancellationToken)
            ?? throw new NotFoundException(nameof(Order), payment.OrderId);

        if (order.CustomerId != userId)
        {
            throw new UnauthorizedException("You do not have access to this payment.");
        }
    }

    private async Task EnsurePaymentMethodAsync(
        Guid checkoutGroupId,
        PaymentMethod expected,
        CancellationToken cancellationToken)
    {
        var payments = await GetPaymentsByGroupAsync(checkoutGroupId, cancellationToken);
        if (payments.Any(p => p.Method != expected && p.Method != PaymentMethod.CreditCard))
        {
            // Allow CreditCard alias for Stripe
            if (!(expected == PaymentMethod.Stripe && payments.All(p =>
                    p.Method is PaymentMethod.Stripe or PaymentMethod.CreditCard or PaymentMethod.DebitCard)))
            {
                throw new BadRequestException($"Checkout is not configured for {expected}.");
            }
        }
    }

    private async Task<IReadOnlyList<Payment>> GetPaymentsByGroupAsync(
        Guid checkoutGroupId,
        CancellationToken cancellationToken)
    {
        var payments = await _unitOfWork.Payments.FindAsync(
            p => p.CheckoutGroupId == checkoutGroupId && !p.IsDeleted,
            cancellationToken);
        return payments;
    }

    private async Task SetProviderSessionAsync(
        Guid checkoutGroupId,
        string sessionId,
        CancellationToken cancellationToken)
    {
        var payments = await GetPaymentsByGroupAsync(checkoutGroupId, cancellationToken);
        foreach (var payment in payments)
        {
            payment.ProviderSessionId = sessionId;
            await _unitOfWork.Payments.UpdateAsync(payment, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<PaymentConfirmationResultDto> MarkCheckoutCapturedAsync(
        Guid checkoutGroupId,
        string transactionId,
        PaymentMethod method,
        CancellationToken cancellationToken)
    {
        var payments = await GetPaymentsByGroupAsync(checkoutGroupId, cancellationToken);
        var orderIds = new List<Guid>();

        foreach (var payment in payments)
        {
            payment.Status = PaymentStatus.Captured;
            payment.TransactionId = transactionId;
            payment.PaidAt = DateTime.UtcNow;
            payment.FailureReason = null;
            payment.Method = method;
            await _unitOfWork.Payments.UpdateAsync(payment, cancellationToken);
            orderIds.Add(payment.OrderId);

            var order = await _unitOfWork.Orders.GetByIdAsync(payment.OrderId, cancellationToken);
            if (order is not null)
            {
                order.PaymentStatus = PaymentStatus.Captured;
                order.Status = OrderStatus.Confirmed;
                await _unitOfWork.Orders.UpdateAsync(order, cancellationToken);
            }
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new PaymentConfirmationResultDto
        {
            Success = true,
            Message = "Payment completed successfully.",
            OrderIds = orderIds,
            GrandTotal = payments.Sum(p => p.Amount)
        };
    }

    private async Task MarkCheckoutFailedAsync(
        Guid checkoutGroupId,
        string reason,
        CancellationToken cancellationToken)
    {
        var payments = await GetPaymentsByGroupAsync(checkoutGroupId, cancellationToken);
        foreach (var payment in payments.Where(p => p.Status == PaymentStatus.Pending))
        {
            payment.Status = PaymentStatus.Failed;
            payment.FailureReason = reason;
            await _unitOfWork.Payments.UpdateAsync(payment, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static PaymentDto MapPayment(Payment payment, string orderNumber) => new()
    {
        Id = payment.Id,
        OrderId = payment.OrderId,
        OrderNumber = orderNumber,
        CheckoutGroupId = payment.CheckoutGroupId,
        PaymentReference = payment.PaymentReference,
        Amount = payment.Amount,
        RefundedAmount = payment.RefundedAmount,
        Currency = payment.Currency,
        Method = payment.Method.ToString(),
        Status = payment.Status.ToString(),
        TransactionId = payment.TransactionId,
        PaidAt = payment.PaidAt,
        RefundedAt = payment.RefundedAt,
        FailureReason = payment.FailureReason,
        CreatedAt = payment.CreatedAt
    };
}
