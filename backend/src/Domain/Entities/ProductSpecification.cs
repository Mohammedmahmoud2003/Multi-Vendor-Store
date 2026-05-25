using MultiVendorECommerce.Domain.Common;

namespace MultiVendorECommerce.Domain.Entities;

public class ProductSpecification : AuditableEntity
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }

    public Product Product { get; set; } = null!;
}
