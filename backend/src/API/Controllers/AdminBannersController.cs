using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.Application.DTOs.Banners;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.API.Controllers;

[Authorize(Roles = UserRoles.Admin)]
[Route("api/admin/banners")]
public class AdminBannersController : ApiControllerBase
{
    private readonly IBannerService _bannerService;
    private readonly IFileStorageService _fileStorage;

    public AdminBannersController(IBannerService bannerService, IFileStorageService fileStorage)
    {
        _bannerService = bannerService;
        _fileStorage = fileStorage;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _bannerService.GetAllBannersAsync(cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _bannerService.GetByIdAsync(id, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBannerDto dto, CancellationToken cancellationToken)
    {
        var result = await _bannerService.CreateAsync(dto, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateBannerDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _bannerService.UpdateAsync(id, dto, cancellationToken);
        return OkResponse(result, "Banner updated.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _bannerService.DeleteAsync(id, cancellationToken);
        return OkResponse<object?>(null, "Banner deleted.");
    }

    [HttpPost("upload-image")]
    public async Task<IActionResult> UploadImage(IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return BadRequest(new { message = "No file uploaded." });
        }

        if (!_fileStorage.IsValidImage(file.FileName, file.Length))
        {
            return BadRequest(new { message = "Invalid image file." });
        }

        await using var stream = file.OpenReadStream();
        var url = await _fileStorage.SaveImageAsync(stream, file.FileName, "banners", cancellationToken);
        return OkResponse(new { imageUrl = url });
    }
}
