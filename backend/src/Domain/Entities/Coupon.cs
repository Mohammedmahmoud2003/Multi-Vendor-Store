using MultiVendorECommerce.Domain.Common;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Domain.Entities;

public class Coupon : AuditableEntity
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public decimal? MaximumDiscountAmount { get; set; }
    public int? UsageLimit { get; set; }
    public int UsedCount { get; set; }
    public DateTime ValidFrom { get; set; }
    public DateTime ValidTo { get; set; }
    public bool IsActive { get; set; } = true;
    public Guid? SellerId { get; set; }

    public Seller? Seller { get; set; }
    public ICollection<Order> Orders { get; set; } = [];
}
