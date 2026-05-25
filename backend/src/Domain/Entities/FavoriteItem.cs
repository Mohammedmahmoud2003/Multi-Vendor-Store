using MultiVendorECommerce.Domain.Common;

namespace MultiVendorECommerce.Domain.Entities;

public class FavoriteItem : AuditableEntity
{
    public Guid UserId { get; set; }
    public Guid ProductId { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public Product Product { get; set; } = null!;
}
