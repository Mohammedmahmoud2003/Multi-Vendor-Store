namespace MultiVendorECommerce.Application.DTOs.Orders;

public class OrderRealtimeUpdateDto
{
    public Guid OrderId { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public Guid CustomerId { get; set; }
    public Guid? SellerUserId { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
