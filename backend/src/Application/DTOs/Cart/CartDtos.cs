using MultiVendorECommerce.Application.DTOs.Products;

namespace MultiVendorECommerce.Application.DTOs.Cart;

public class CartDto
{
    public Guid Id { get; set; }
    public int ItemCount { get; set; }
    public decimal SubTotal { get; set; }
    public IReadOnlyList<CartItemDto> Items { get; set; } = [];
}

public class CartItemDto
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal LineTotal { get; set; }
    public ProductSummaryDto? Product { get; set; }
}

public class AddToCartItemDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemQuantityDto
{
    public int Quantity { get; set; }
}

public class MergeGuestCartDto
{
    public IReadOnlyList<GuestCartLineDto> Items { get; set; } = [];
}

public class GuestCartLineDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
