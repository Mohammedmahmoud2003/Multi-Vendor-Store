using AutoMapper;
using Microsoft.Extensions.Options;
using MultiVendorECommerce.Application.DTOs.Checkout;
using MultiVendorECommerce.Application.DTOs.Products;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Application.Settings;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class CheckoutService : ICheckoutService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ICouponService _couponService;
    private readonly IGuestCustomerService _guestCustomerService;
    private readonly IOrderNotificationService _orderNotificationService;
    private readonly CheckoutSettings _settings;

    public CheckoutService(
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ICouponService couponService,
        IGuestCustomerService guestCustomerService,
        IOrderNotificationService orderNotificationService,
        IOptions<CheckoutSettings> settings)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _couponService = couponService;
        _guestCustomerService = guestCustomerService;
        _orderNotificationService = orderNotificationService;
        _settings = settings.Value;
    }

    public Task<CheckoutPreviewDto> PreviewForUserAsync(
        Guid userId,
        CheckoutPreviewRequestDto request,
        CancellationToken cancellationToken = default) =>
        BuildPreviewAsync(userId, request, cancellationToken);

    public Task<CheckoutPreviewDto> PreviewGuestAsync(
        CheckoutPreviewRequestDto request,
        CancellationToken cancellationToken = default) =>
        BuildPreviewAsync(null, request, cancellationToken);

    public async Task<CheckoutResultDto> PlaceOrderAsync(
        Guid userId,
        PlaceCheckoutDto request,
        CancellationToken cancellationToken = default)
    {
        var lines = await LoadCartLinesAsync(userId, cancellationToken);
        if (lines.Count == 0)
        {
            throw new BadRequestException("Your cart is empty.");
        }

        var shipping = await ResolveShippingAsync(userId, request.ShippingAddressId, request.ShippingAddress, cancellationToken);
        var previewRequest = new CheckoutPreviewRequestDto { CouponCode = request.CouponCode };
        var preview = await BuildPreviewInternalAsync(lines, previewRequest, cancellationToken);

        return await CreateOrdersAsync(
            userId,
            lines,
            shipping,
            preview,
            request.CouponCode,
            request.Notes,
            request.PaymentMethod,
            clearCart: true,
            cancellationToken);
    }

    public async Task<CheckoutResultDto> PlaceGuestOrderAsync(
        GuestCheckoutDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.Items.Count == 0)
        {
            throw new BadRequestException("Cart is empty.");
        }

        var customerId = await _guestCustomerService.GetOrCreateCustomerAsync(
            request.Email,
            request.FirstName,
            request.LastName,
            cancellationToken);

        var lines = await LoadLinesFromGuestItemsAsync(request.Items, cancellationToken);
        var shipping = ((Address?)null, request.ShippingAddress);
        var previewRequest = new CheckoutPreviewRequestDto
        {
            CouponCode = request.CouponCode,
            Items = request.Items
        };
        var preview = await BuildPreviewInternalAsync(lines, previewRequest, cancellationToken);

        return await CreateOrdersAsync(
            customerId,
            lines,
            shipping,
            preview,
            request.CouponCode,
            request.Notes,
            request.PaymentMethod,
            clearCart: false,
            cancellationToken);
    }

    private async Task<CheckoutPreviewDto> BuildPreviewAsync(
        Guid? userId,
        CheckoutPreviewRequestDto request,
        CancellationToken cancellationToken)
    {
        IReadOnlyList<CheckoutLineDto> lines;
        if (userId.HasValue && (request.Items is null || request.Items.Count == 0))
        {
            lines = await LoadCartLinesAsync(userId.Value, cancellationToken);
        }
        else if (request.Items is { Count: > 0 })
        {
            lines = await LoadLinesFromGuestItemsAsync(request.Items, cancellationToken);
        }
        else if (userId.HasValue)
        {
            lines = await LoadCartLinesAsync(userId.Value, cancellationToken);
        }
        else
        {
            throw new BadRequestException("No items to preview.");
        }

        return await BuildPreviewInternalAsync(lines, request, cancellationToken);
    }

    private async Task<CheckoutPreviewDto> BuildPreviewInternalAsync(
        IReadOnlyList<CheckoutLineDto> lines,
        CheckoutPreviewRequestDto request,
        CancellationToken cancellationToken)
    {
        if (lines.Count == 0)
        {
            return new CheckoutPreviewDto();
        }

        var subTotal = lines.Sum(l => l.LineTotal);
        var (coupon, _, waivesShipping, message) = await _couponService.ResolveCouponAsync(
            request.CouponCode,
            subTotal,
            cancellationToken);

        var pricing = CheckoutPricingHelper.Calculate(subTotal, coupon, waivesShipping, message, _settings);

        return new CheckoutPreviewDto
        {
            SubTotal = pricing.SubTotal,
            DiscountAmount = pricing.DiscountAmount,
            TaxAmount = pricing.TaxAmount,
            ShippingAmount = pricing.ShippingAmount,
            TotalAmount = pricing.TotalAmount,
            AppliedCouponCode = pricing.AppliedCouponCode,
            CouponMessage = pricing.CouponMessage,
            Items = lines
        };
    }

    private async Task<CheckoutResultDto> CreateOrdersAsync(
        Guid customerId,
        IReadOnlyList<CheckoutLineDto> lines,
        (Address? AddressEntity, CheckoutShippingAddressDto Inline) shipping,
        CheckoutPreviewDto preview,
        string? couponCode,
        string? notes,
        string paymentMethod,
        bool clearCart,
        CancellationToken cancellationToken)
    {
        var (coupon, _, _, _) = await _couponService.ResolveCouponAsync(couponCode, preview.SubTotal, cancellationToken);
        var sellerGroups = lines.GroupBy(l => l.SellerId).ToList();
        var placedOrders = new List<PlacedOrderDto>();
        var orderIds = new List<Guid>();
        var paymentIds = new List<Guid>();
        var checkoutGroupId = Guid.NewGuid();
        var parsedMethod = ParsePaymentMethod(paymentMethod);
        var orderSubTotal = preview.SubTotal;

        await _unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var orderSequence = 0;
            foreach (var group in sellerGroups)
            {
                orderSequence++;
                var sellerSubTotal = group.Sum(l => l.LineTotal);
                var (discount, tax, shippingAmount) = CheckoutPricingHelper.AllocateSellerTotals(
                    sellerSubTotal,
                    orderSubTotal,
                    preview.DiscountAmount,
                    preview.TaxAmount,
                    preview.ShippingAmount);

                var total = sellerSubTotal - discount + tax + shippingAmount;

                var order = new Order
                {
                    OrderNumber = GenerateOrderNumber(orderSequence),
                    CustomerId = customerId,
                    SellerId = group.Key,
                    CouponId = coupon?.Id,
                    ShippingAddressId = shipping.AddressEntity?.Id,
                    Status = OrderStatus.Pending,
                    PaymentStatus = PaymentStatus.Pending,
                    SubTotal = sellerSubTotal,
                    DiscountAmount = discount,
                    TaxAmount = tax,
                    ShippingAmount = shippingAmount,
                    TotalAmount = total,
                    ShippingStreet = shipping.Inline.Street,
                    ShippingCity = shipping.Inline.City,
                    ShippingState = shipping.Inline.State,
                    ShippingCountry = shipping.Inline.Country,
                    ShippingPostalCode = shipping.Inline.PostalCode,
                    Notes = notes
                };

                await _unitOfWork.Orders.AddAsync(order, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);

                foreach (var line in group)
                {
                    await _unitOfWork.Repository<OrderItem>().AddAsync(new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = line.ProductId,
                        ProductName = line.ProductName,
                        Sku = await GetProductSkuAsync(line.ProductId, cancellationToken),
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice,
                        LineTotal = line.LineTotal
                    }, cancellationToken);

                    await DecrementStockAsync(line.ProductId, line.Quantity, cancellationToken);
                }

                var payment = new Payment
                {
                    OrderId = order.Id,
                    CheckoutGroupId = checkoutGroupId,
                    PaymentReference = $"PAY-{order.OrderNumber}",
                    Amount = total,
                    Method = parsedMethod,
                    Status = PaymentStatus.Pending
                };
                await _unitOfWork.Payments.AddAsync(payment, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
                paymentIds.Add(payment.Id);
                orderIds.Add(order.Id);

                var sellers = await _unitOfWork.Sellers.FindAsync(s => s.Id == group.Key, cancellationToken);
                placedOrders.Add(new PlacedOrderDto
                {
                    Id = order.Id,
                    OrderNumber = order.OrderNumber,
                    SellerName = sellers.FirstOrDefault()?.StoreName ?? string.Empty,
                    TotalAmount = total
                });
            }

            if (coupon is not null)
            {
                coupon.UsedCount++;
                await _unitOfWork.Coupons.UpdateAsync(coupon, cancellationToken);
            }

            if (clearCart)
            {
                await ClearUserCartAsync(customerId, cancellationToken);
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            foreach (var orderId in orderIds)
            {
                var placedOrder = await _unitOfWork.Orders.GetByIdAsync(orderId, cancellationToken);
                if (placedOrder is not null)
                {
                    await RecordInitialStatusHistoryAsync(placedOrder, cancellationToken);
                    await _orderNotificationService.NotifyOrderPlacedAsync(placedOrder, cancellationToken);
                }
            }

            var grandTotal = placedOrders.Sum(o => o.TotalAmount);
            return new CheckoutResultDto
            {
                CheckoutGroupId = checkoutGroupId,
                Orders = placedOrders,
                OrderIds = orderIds,
                PaymentIds = paymentIds,
                GrandTotal = grandTotal,
                PaymentMethod = paymentMethod,
                RequiresOnlinePayment = RequiresOnlinePayment(parsedMethod)
            };
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    private async Task<IReadOnlyList<CheckoutLineDto>> LoadCartLinesAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        var carts = await _unitOfWork.Carts.FindAsync(c => c.UserId == userId && !c.IsDeleted, cancellationToken);
        var cart = carts.FirstOrDefault();
        if (cart is null)
        {
            return [];
        }

        var items = await _unitOfWork.Repository<CartItem>()
            .FindAsync(i => i.CartId == cart.Id, cancellationToken);

        return await MapCheckoutLinesAsync(items.Select(i => (i.ProductId, i.Quantity, i.UnitPrice)).ToList(), cancellationToken);
    }

    private async Task<IReadOnlyList<CheckoutLineDto>> LoadLinesFromGuestItemsAsync(
        IReadOnlyList<GuestCheckoutLineDto> items,
        CancellationToken cancellationToken)
    {
        var productIds = items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _unitOfWork.Products.FindAsync(
            p => productIds.Contains(p.Id) && !p.IsDeleted && p.IsActive,
            cancellationToken);

        var productLookup = products.ToDictionary(p => p.Id);
        var lines = new List<(Guid ProductId, int Quantity, decimal UnitPrice)>();

        foreach (var item in items.Where(i => i.Quantity > 0))
        {
            if (!productLookup.TryGetValue(item.ProductId, out var product))
            {
                throw new NotFoundException(nameof(Product), item.ProductId);
            }

            if (item.Quantity > product.StockQuantity)
            {
                throw new BadRequestException($"Only {product.StockQuantity} in stock for {product.Name}.");
            }

            lines.Add((product.Id, item.Quantity, product.Price));
        }

        return await MapCheckoutLinesAsync(lines, cancellationToken);
    }

    private async Task<IReadOnlyList<CheckoutLineDto>> MapCheckoutLinesAsync(
        IReadOnlyList<(Guid ProductId, int Quantity, decimal UnitPrice)> lines,
        CancellationToken cancellationToken)
    {
        var summaries = await ProductCatalogHelper.MapProductSummariesAsync(
            _unitOfWork,
            _mapper,
            lines.Select(l => l.ProductId),
            cancellationToken);

        var summaryLookup = summaries.ToDictionary(p => p.Id);
        var sellers = await _unitOfWork.Sellers.FindAsync(
            s => summaries.Select(p => p.SellerId).Distinct().Contains(s.Id),
            cancellationToken);
        var sellerLookup = sellers.ToDictionary(s => s.Id, s => s.StoreName);

        return lines.Select(l =>
        {
            var summary = summaryLookup[l.ProductId];
            return new CheckoutLineDto
            {
                ProductId = l.ProductId,
                ProductName = summary.Name,
                PrimaryImageUrl = summary.PrimaryImageUrl,
                SellerId = summary.SellerId,
                SellerName = sellerLookup.GetValueOrDefault(summary.SellerId, string.Empty),
                Quantity = l.Quantity,
                UnitPrice = l.UnitPrice,
                LineTotal = l.UnitPrice * l.Quantity
            };
        }).ToList();
    }

    private async Task<(Address? AddressEntity, CheckoutShippingAddressDto Inline)> ResolveShippingAsync(
        Guid userId,
        Guid? shippingAddressId,
        CheckoutShippingAddressDto? inline,
        CancellationToken cancellationToken)
    {
        if (shippingAddressId.HasValue)
        {
            var addresses = await _unitOfWork.Repository<Address>()
                .FindAsync(a => a.Id == shippingAddressId.Value && a.UserId == userId && !a.IsDeleted, cancellationToken);

            var address = addresses.FirstOrDefault()
                ?? throw new NotFoundException(nameof(Address), shippingAddressId.Value);

            return (address, MapAddress(address));
        }

        if (inline is not null && !string.IsNullOrWhiteSpace(inline.Street))
        {
            return (null, inline);
        }

        throw new BadRequestException("A shipping address is required.");
    }

    private static CheckoutShippingAddressDto MapAddress(Address address) => new()
    {
        Street = address.Street,
        Street2 = address.Street2,
        City = address.City,
        State = address.State,
        Country = address.Country,
        PostalCode = address.PostalCode,
        PhoneNumber = address.PhoneNumber
    };

    private async Task ClearUserCartAsync(Guid userId, CancellationToken cancellationToken)
    {
        var carts = await _unitOfWork.Carts.FindAsync(c => c.UserId == userId && !c.IsDeleted, cancellationToken);
        var cart = carts.FirstOrDefault();
        if (cart is null)
        {
            return;
        }

        var items = await _unitOfWork.Repository<CartItem>()
            .FindAsync(i => i.CartId == cart.Id, cancellationToken);

        foreach (var item in items)
        {
            await _unitOfWork.Repository<CartItem>().DeleteAsync(item, cancellationToken);
        }
    }

    private async Task DecrementStockAsync(Guid productId, int quantity, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), productId);

        if (product.StockQuantity < quantity)
        {
            throw new BadRequestException($"Insufficient stock for {product.Name}.");
        }

        product.StockQuantity -= quantity;
        product.TotalSold += quantity;
        await _unitOfWork.Products.UpdateAsync(product, cancellationToken);
    }

    private async Task<string> GetProductSkuAsync(Guid productId, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId, cancellationToken);
        return product?.Sku ?? string.Empty;
    }

    private static string GenerateOrderNumber(int sequence) =>
        $"ORD-{DateTime.UtcNow:yyyyMMddHHmmss}-{sequence:D3}";

    private static PaymentMethod ParsePaymentMethod(string method) =>
        method.ToUpperInvariant() switch
        {
            "STRIPE" or "CREDITCARD" or "CARD" or "DEBITCARD" => PaymentMethod.Stripe,
            "PAYPAL" => PaymentMethod.PayPal,
            "CASHONDELIVERY" or "COD" => PaymentMethod.CashOnDelivery,
            _ => Enum.TryParse<PaymentMethod>(method, true, out var parsed)
                ? parsed
                : PaymentMethod.Stripe
        };

    private static bool RequiresOnlinePayment(PaymentMethod method) =>
        method is PaymentMethod.Stripe or PaymentMethod.PayPal or PaymentMethod.CreditCard or PaymentMethod.DebitCard;

    private async Task RecordInitialStatusHistoryAsync(Order order, CancellationToken cancellationToken)
    {
        await _unitOfWork.Repository<OrderStatusHistory>().AddAsync(new OrderStatusHistory
        {
            OrderId = order.Id,
            FromStatus = OrderStatus.Pending,
            ToStatus = OrderStatus.Pending,
            Note = "Order placed",
            ChangedAt = DateTime.UtcNow
        }, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
