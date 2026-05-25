using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.DTOs.Files;
using MultiVendorECommerce.Application.DTOs.Users;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Controllers;

[Authorize]
public class UsersController : ApiControllerBase
{
    private readonly IUserProfileService _profileService;
    private readonly IFileStorageService _fileStorage;

    public UsersController(IUserProfileService profileService, IFileStorageService fileStorage)
    {
        _profileService = profileService;
        _fileStorage = fileStorage;
    }

    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var result = await _profileService.GetProfileAsync(User.GetUserId(), cancellationToken);
        return OkResponse(result);
    }

    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile(
        [FromBody] UpdateProfileDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _profileService.UpdateProfileAsync(User.GetUserId(), dto, cancellationToken);
        return OkResponse(result, "Profile updated successfully.");
    }

    [HttpPost("vendor-request")]
    public async Task<IActionResult> RequestVendor(
        [FromBody] CreateVendorRequestDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _profileService.RequestVendorAsync(User.GetUserId(), dto, cancellationToken);
        return OkResponse(result, "Vendor request submitted successfully.");
    }

    [HttpPost("profile/image")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> UploadProfileImage(IFormFile file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return FailResponse("No file uploaded.");
        }

        if (!_fileStorage.IsValidImage(file.FileName, file.Length))
        {
            return FailResponse("Invalid image file. Allowed: JPG, PNG, WEBP, GIF. Max 5 MB.");
        }

        var userId = User.GetUserId();
        var current = await _profileService.GetProfileAsync(userId, cancellationToken);

        await using var stream = file.OpenReadStream();
        var url = await _fileStorage.SaveImageAsync(stream, file.FileName, "profiles", cancellationToken);

        if (!string.IsNullOrEmpty(current.ProfileImageUrl))
        {
            await _fileStorage.DeleteFileAsync(current.ProfileImageUrl, cancellationToken);
        }

        var profile = await _profileService.UpdateProfileImageAsync(userId, url, cancellationToken);
        return OkResponse(new FileUploadResultDto { Url = url, FileName = file.FileName }, "Profile image updated.");
    }
}
