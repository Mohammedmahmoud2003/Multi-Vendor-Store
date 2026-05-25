using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Admin;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IAdminUserService
{
    Task<PaginatedResult<AdminUserListDto>> GetUsersAsync(
        PaginationQuery query,
        string? role,
        bool includeDeleted,
        CancellationToken cancellationToken = default);

    Task<AdminUserListDto> GetUserByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<AdminUserListDto> UpdateUserAsync(
        Guid id,
        UpdateAdminUserDto dto,
        CancellationToken cancellationToken = default);

    Task<AdminUserListDto> UpdateUserRolesAsync(
        Guid id,
        UpdateAdminUserRolesDto dto,
        Guid actingUserId,
        CancellationToken cancellationToken = default);

    Task<AdminUserListDto> ApproveSellerAsync(Guid id, CancellationToken cancellationToken = default);
    Task<AdminUserListDto> RejectSellerAsync(Guid id, CancellationToken cancellationToken = default);

    Task RestrictUserAsync(Guid id, CancellationToken cancellationToken = default);

    Task UnrestrictUserAsync(Guid id, CancellationToken cancellationToken = default);

    Task SoftDeleteUserAsync(Guid id, CancellationToken cancellationToken = default);

    Task RestoreUserAsync(Guid id, CancellationToken cancellationToken = default);
}
