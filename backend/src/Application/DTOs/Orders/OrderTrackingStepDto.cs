namespace MultiVendorECommerce.Application.DTOs.Orders;

public class OrderTrackingStepDto
{
    public string Status { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public bool IsCurrent { get; set; }
    public DateTime? CompletedAt { get; set; }
}
