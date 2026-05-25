namespace MultiVendorECommerce.Application.DTOs.Vendors;

public class VendorDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? LogoUrl { get; set; }
    public bool IsApproved { get; set; }
    public bool IsActive { get; set; }
}
