using MultiVendorECommerce.Application.DTOs.Addresses;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IAddressService
{
    Task<IReadOnlyList<AddressDto>> GetAddressesAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<AddressDto> GetByIdAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default);
    Task<AddressDto> CreateAsync(Guid userId, CreateAddressDto dto, CancellationToken cancellationToken = default);
    Task<AddressDto> UpdateAsync(Guid userId, Guid addressId, UpdateAddressDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default);
    Task<AddressDto> SetDefaultAsync(Guid userId, Guid addressId, CancellationToken cancellationToken = default);
}
