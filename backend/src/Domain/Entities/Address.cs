using MultiVendorECommerce.Domain.Common;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Domain.Entities;

public class Address : AuditableEntity
{
    public Guid UserId { get; set; }
    public string Label { get; set; } = string.Empty;
    public AddressType AddressType { get; set; } = AddressType.Shipping;
    public string Street { get; set; } = string.Empty;
    public string? Street2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public bool IsDefault { get; set; }

    public ApplicationUser User { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = [];
}
