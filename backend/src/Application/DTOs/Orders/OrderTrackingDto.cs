namespace MultiVendorECommerce.Application.DTOs.Orders;

public class OrderTrackingDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ShippedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public IReadOnlyList<OrderStatusHistoryDto> StatusHistory { get; set; } = [];
    public IReadOnlyList<OrderTrackingStepDto> Steps { get; set; } = [];
}
