namespace MultiVendorECommerce.Application.DTOs.Users;

public class ProfileDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? ProfileImageUrl { get; set; }
    public bool EmailConfirmed { get; set; }
    public IReadOnlyList<string> Roles { get; set; } = [];
    public string? SellerStoreName { get; set; }
    public bool? SellerIsApproved { get; set; }
    public string? SellerStatus { get; set; }
}
