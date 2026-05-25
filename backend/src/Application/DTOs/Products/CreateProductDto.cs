namespace MultiVendorECommerce.Application.DTOs.Products;

public class CreateProductDto
{
    /// <summary>Optional. Admin can assign product to a specific seller.</summary>
    public Guid? SellerId { get; set; }
    public Guid CategoryId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; } = 5;
    public bool IsFeatured { get; set; }
    public IReadOnlyList<ProductSpecificationInputDto> Specifications { get; set; } = [];
}
