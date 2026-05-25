using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Products;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.API.Controllers;

public class ProductsController : ApiControllerBase
{
    private readonly IProductService _productService;
    private readonly IFileStorageService _fileStorage;

    public ProductsController(IProductService productService, IFileStorageService fileStorage)
    {
        _productService = productService;
        _fileStorage = fileStorage;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Search([FromQuery] ProductFilterQuery query, CancellationToken cancellationToken)
    {
        var result = await _productService.SearchAsync(query, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _productService.GetByIdAsync(id, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("manage/{id:guid}")]
    [Authorize(Roles = $"{UserRoles.Seller},{UserRoles.Vendor},{UserRoles.Admin}")]
    public async Task<IActionResult> GetForManagement(Guid id, CancellationToken cancellationToken)
    {
        var result = await _productService.GetDetailForManagementAsync(
            User.GetUserId(), id, User.IsInRole(UserRoles.Admin), cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("my")]
    [Authorize(Roles = $"{UserRoles.Seller},{UserRoles.Vendor}")]
    public async Task<IActionResult> GetMyProducts([FromQuery] ProductFilterQuery query, CancellationToken cancellationToken)
    {
        var result = await _productService.GetMyProductsAsync(User.GetUserId(), query, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("admin/all")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetAllForAdmin([FromQuery] ProductFilterQuery query, CancellationToken cancellationToken)
    {
        var result = await _productService.GetAllForAdminAsync(query, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = $"{UserRoles.Seller},{UserRoles.Vendor},{UserRoles.Admin}")]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto, CancellationToken cancellationToken)
    {
        var isAdmin = User.IsInRole(UserRoles.Admin);
        var result = await _productService.CreateAsync(User.GetUserId(), dto, isAdmin, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = $"{UserRoles.Seller},{UserRoles.Vendor},{UserRoles.Admin}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductDto dto, CancellationToken cancellationToken)
    {
        var isAdmin = User.IsInRole(UserRoles.Admin);
        var result = await _productService.UpdateAsync(User.GetUserId(), id, dto, isAdmin, cancellationToken);
        return OkResponse(result, "Product updated successfully.");
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = $"{UserRoles.Seller},{UserRoles.Vendor},{UserRoles.Admin}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var isAdmin = User.IsInRole(UserRoles.Admin);
        await _productService.DeleteAsync(User.GetUserId(), id, isAdmin, cancellationToken);
        return OkResponse<object?>(null, "Product deleted successfully.");
    }

    [HttpPatch("{id:guid}/inventory")]
    [Authorize(Roles = $"{UserRoles.Seller},{UserRoles.Vendor},{UserRoles.Admin}")]
    public async Task<IActionResult> UpdateInventory(
        Guid id,
        [FromBody] UpdateInventoryDto dto,
        CancellationToken cancellationToken)
    {
        var isAdmin = User.IsInRole(UserRoles.Admin);
        var result = await _productService.UpdateInventoryAsync(User.GetUserId(), id, dto, isAdmin, cancellationToken);
        return OkResponse(result, "Inventory updated successfully.");
    }

    [HttpPost("{id:guid}/images")]
    [Authorize(Roles = $"{UserRoles.Seller},{UserRoles.Vendor},{UserRoles.Admin}")]
    [RequestSizeLimit(6 * 1024 * 1024)]
    public async Task<IActionResult> UploadImage(
        Guid id,
        IFormFile file,
        [FromQuery] bool isPrimary = false,
        [FromQuery] string? altText = null,
        CancellationToken cancellationToken = default)
    {
        if (file is null || file.Length == 0)
        {
            return FailResponse("No file uploaded.");
        }

        if (!_fileStorage.IsValidImage(file.FileName, file.Length))
        {
            return FailResponse("Invalid image file. Allowed: JPG, PNG, WEBP, GIF. Max 5 MB.");
        }

        await using var stream = file.OpenReadStream();
        var url = await _fileStorage.SaveImageAsync(stream, file.FileName, "products", cancellationToken);

        var isAdmin = User.IsInRole(UserRoles.Admin);
        var result = await _productService.AddImageAsync(
            User.GetUserId(), id, url, altText, isPrimary, isAdmin, cancellationToken);

        return OkResponse(result, "Image uploaded.");
    }

    [HttpDelete("images/{imageId:guid}")]
    [Authorize(Roles = $"{UserRoles.Seller},{UserRoles.Vendor},{UserRoles.Admin}")]
    public async Task<IActionResult> DeleteImage(Guid imageId, CancellationToken cancellationToken)
    {
        var isAdmin = User.IsInRole(UserRoles.Admin);
        await _productService.DeleteImageAsync(User.GetUserId(), imageId, isAdmin, cancellationToken);
        return OkResponse<object?>(null, "Image deleted successfully.");
    }
}
