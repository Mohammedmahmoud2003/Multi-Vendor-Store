using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Controllers;

[Authorize]
public class FavoritesController : ApiControllerBase
{
    private readonly IFavoriteService _favoriteService;

    public FavoritesController(IFavoriteService favoriteService)
    {
        _favoriteService = favoriteService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _favoriteService.GetItemsAsync(User.GetUserId(), cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{productId:guid}/exists")]
    public async Task<IActionResult> Exists(Guid productId, CancellationToken cancellationToken)
    {
        var exists = await _favoriteService.ContainsAsync(User.GetUserId(), productId, cancellationToken);
        return OkResponse(new { exists });
    }

    [HttpPost("{productId:guid}")]
    public async Task<IActionResult> Add(Guid productId, CancellationToken cancellationToken)
    {
        var result = await _favoriteService.AddAsync(User.GetUserId(), productId, cancellationToken);
        return OkResponse(result, "Added to favorites.");
    }

    [HttpDelete("{productId:guid}")]
    public async Task<IActionResult> Remove(Guid productId, CancellationToken cancellationToken)
    {
        await _favoriteService.RemoveAsync(User.GetUserId(), productId, cancellationToken);
        return OkResponse<object?>(null, "Removed from favorites.");
    }
}
