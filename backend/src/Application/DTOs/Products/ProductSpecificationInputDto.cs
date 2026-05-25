namespace MultiVendorECommerce.Application.DTOs.Products;

public class ProductSpecificationInputDto
{
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}
