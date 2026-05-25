using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Admin;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.API.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/users")]
public class AdminUsersController : ApiControllerBase
{
    private readonly IAdminUserService _adminUserService;

    public AdminUsersController(IAdminUserService adminUserService)
    {
        _adminUserService = adminUserService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationQuery query,
        [FromQuery] string? role,
        [FromQuery] bool includeDeleted = false,
        CancellationToken cancellationToken = default)
    {
        var result = await _adminUserService.GetUsersAsync(query, role, includeDeleted, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _adminUserService.GetUserByIdAsync(id, cancellationToken);
        return OkResponse(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateAdminUserDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _adminUserService.UpdateUserAsync(id, dto, cancellationToken);
        return OkResponse(result, "User updated.");
    }

    [HttpPut("{id:guid}/roles")]
    public async Task<IActionResult> UpdateRoles(
        Guid id,
        [FromBody] UpdateAdminUserRolesDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _adminUserService.UpdateUserRolesAsync(id, dto, User.GetUserId(), cancellationToken);
        return OkResponse(result, "User roles updated.");
    }

    [HttpPost("{id:guid}/approve-seller")]
    public async Task<IActionResult> ApproveSeller(Guid id, CancellationToken cancellationToken)
    {
        var result = await _adminUserService.ApproveSellerAsync(id, cancellationToken);
        return OkResponse(result, "Seller approved.");
    }

    [HttpPost("{id:guid}/reject-seller")]
    public async Task<IActionResult> RejectSeller(Guid id, CancellationToken cancellationToken)
    {
        var result = await _adminUserService.RejectSellerAsync(id, cancellationToken);
        return OkResponse(result, "Seller rejected.");
    }

    [HttpPost("{id:guid}/restrict")]
    public async Task<IActionResult> Restrict(Guid id, CancellationToken cancellationToken)
    {
        await _adminUserService.RestrictUserAsync(id, cancellationToken);
        return OkResponse<object?>(null, "User restricted.");
    }

    [HttpPost("{id:guid}/unrestrict")]
    public async Task<IActionResult> Unrestrict(Guid id, CancellationToken cancellationToken)
    {
        await _adminUserService.UnrestrictUserAsync(id, cancellationToken);
        return OkResponse<object?>(null, "User unrestricted.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> SoftDelete(Guid id, CancellationToken cancellationToken)
    {
        await _adminUserService.SoftDeleteUserAsync(id, cancellationToken);
        return OkResponse<object?>(null, "User deleted.");
    }

    [HttpPost("{id:guid}/restore")]
    public async Task<IActionResult> Restore(Guid id, CancellationToken cancellationToken)
    {
        await _adminUserService.RestoreUserAsync(id, cancellationToken);
        return OkResponse<object?>(null, "User restored.");
    }
}
