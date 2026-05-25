using MultiVendorECommerce.Domain.Common;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Domain.Entities;

public class SellerPayout : AuditableEntity
{
    public Guid SellerId { get; set; }
    public string PayoutReference { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public PayoutMethod Method { get; set; }
    public PayoutStatus Status { get; set; } = PayoutStatus.Pending;
    public string? Note { get; set; }
    public string? FailureReason { get; set; }
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }

    public Seller Seller { get; set; } = null!;
}

