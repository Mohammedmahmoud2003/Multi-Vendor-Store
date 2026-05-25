namespace MultiVendorECommerce.Application.DTOs.Checkout;

public class CheckoutPreviewRequestDto
{
    public string? CouponCode { get; set; }
    public Guid? ShippingAddressId { get; set; }
    public IReadOnlyList<GuestCheckoutLineDto>? Items { get; set; }
}

public class GuestCheckoutLineDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CheckoutPreviewDto
{
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal ShippingAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public string? AppliedCouponCode { get; set; }
    public string? CouponMessage { get; set; }
    public IReadOnlyList<CheckoutLineDto> Items { get; set; } = [];
}

public class CheckoutLineDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? PrimaryImageUrl { get; set; }
    public Guid SellerId { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
}

public class PlaceCheckoutDto
{
    public Guid? ShippingAddressId { get; set; }
    public CheckoutShippingAddressDto? ShippingAddress { get; set; }
    public string? CouponCode { get; set; }
    public string? Notes { get; set; }
    public string PaymentMethod { get; set; } = "Card";
}

public class CheckoutShippingAddressDto
{
    public string Street { get; set; } = string.Empty;
    public string? Street2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}

public class GuestCheckoutDto
{
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public CheckoutShippingAddressDto ShippingAddress { get; set; } = new();
    public IReadOnlyList<GuestCheckoutLineDto> Items { get; set; } = [];
    public string? CouponCode { get; set; }
    public string? Notes { get; set; }
    public string PaymentMethod { get; set; } = "Card";
}

public class CheckoutResultDto
{
    public Guid CheckoutGroupId { get; set; }
    public IReadOnlyList<PlacedOrderDto> Orders { get; set; } = [];
    public IReadOnlyList<Guid> OrderIds { get; set; } = [];
    public IReadOnlyList<Guid> PaymentIds { get; set; } = [];
    public decimal GrandTotal { get; set; }
    public bool RequiresOnlinePayment { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
}

public class PlacedOrderDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
}
