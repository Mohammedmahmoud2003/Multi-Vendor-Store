namespace MultiVendorECommerce.Application.DTOs.Products;

public class ProductDetailDto : ProductDto
{
    public string? ShortDescription { get; set; }
    public IReadOnlyList<ProductImageDto> Images { get; set; } = [];
    public IReadOnlyList<ProductSpecificationDto> Specifications { get; set; } = [];
}
