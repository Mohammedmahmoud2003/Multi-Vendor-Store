namespace MultiVendorECommerce.Application.DTOs.Products;

public class ProductSummaryDto
{
    public Guid Id { get; set; }
    public Guid SellerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public string? PrimaryImageUrl { get; set; }
    public double AverageRating { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
