namespace MultiVendorECommerce.Application.DTOs.Admin;

public class AdminUserListDto
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsLockedOut { get; set; }
    public bool EmailConfirmed { get; set; }
    public IReadOnlyList<string> Roles { get; set; } = [];
    public string? SellerStoreName { get; set; }
    public bool? SellerIsApproved { get; set; }
    public string? SellerStatus { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class UpdateAdminUserDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public bool? IsActive { get; set; }
}

public class UpdateAdminUserRolesDto
{
    public IReadOnlyList<string> Roles { get; set; } = [];
}
