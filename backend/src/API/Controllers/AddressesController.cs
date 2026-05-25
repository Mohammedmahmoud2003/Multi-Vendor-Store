using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MultiVendorECommerce.API.Extensions;
using MultiVendorECommerce.Application.DTOs.Addresses;
using MultiVendorECommerce.Application.Interfaces;

namespace MultiVendorECommerce.API.Controllers;

[Authorize]
public class AddressesController : ApiControllerBase
{
    private readonly IAddressService _addressService;

    public AddressesController(IAddressService addressService)
    {
        _addressService = addressService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var result = await _addressService.GetAddressesAsync(User.GetUserId(), cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _addressService.GetByIdAsync(User.GetUserId(), id, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateAddressDto dto, CancellationToken cancellationToken)
    {
        var result = await _addressService.CreateAsync(User.GetUserId(), dto, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateAddressDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _addressService.UpdateAsync(User.GetUserId(), id, dto, cancellationToken);
        return OkResponse(result, "Address updated successfully.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _addressService.DeleteAsync(User.GetUserId(), id, cancellationToken);
        return OkResponse<object?>(null, "Address deleted successfully.");
    }

    [HttpPost("{id:guid}/default")]
    public async Task<IActionResult> SetDefault(Guid id, CancellationToken cancellationToken)
    {
        var result = await _addressService.SetDefaultAsync(User.GetUserId(), id, cancellationToken);
        return OkResponse(result, "Default address updated.");
    }
}
