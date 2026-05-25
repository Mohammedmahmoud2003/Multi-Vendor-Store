using MultiVendorECommerce.Domain.Common;

namespace MultiVendorECommerce.Domain.Entities;

public class Cart : AuditableEntity
{
    public Guid UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public ICollection<CartItem> Items { get; set; } = [];
}
