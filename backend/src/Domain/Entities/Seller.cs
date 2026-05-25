using MultiVendorECommerce.Domain.Common;

namespace MultiVendorECommerce.Domain.Entities;

public class Seller : AuditableEntity
{
    public Guid UserId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? BusinessEmail { get; set; }
    public string? TaxId { get; set; }
    public string? LogoUrl { get; set; }
    public string? BannerUrl { get; set; }
    public bool IsApproved { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal CommissionRate { get; set; } = 10m;
    public double AverageRating { get; set; }
    public int TotalSales { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = [];
    public ICollection<Order> Orders { get; set; } = [];
    public ICollection<Coupon> Coupons { get; set; } = [];
}
