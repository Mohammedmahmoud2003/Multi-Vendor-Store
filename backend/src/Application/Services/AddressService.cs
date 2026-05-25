using AutoMapper;
using MultiVendorECommerce.Application.DTOs.Addresses;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class AddressService : IAddressService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AddressService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<AddressDto>> GetAddressesAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var addresses = await _unitOfWork.Repository<Address>()
            .FindAsync(a => a.UserId == userId && !a.IsDeleted, cancellationToken);

        return _mapper.Map<IReadOnlyList<AddressDto>>(
            addresses.OrderByDescending(a => a.IsDefault).ThenBy(a => a.Label));
    }

    public async Task<AddressDto> GetByIdAsync(
        Guid userId,
        Guid addressId,
        CancellationToken cancellationToken = default)
    {
        var address = await GetOwnedAddressAsync(userId, addressId, cancellationToken);
        return _mapper.Map<AddressDto>(address);
    }

    public async Task<AddressDto> CreateAsync(
        Guid userId,
        CreateAddressDto dto,
        CancellationToken cancellationToken = default)
    {
        if (dto.IsDefault)
        {
            await ClearDefaultAddressesAsync(userId, cancellationToken);
        }

        var address = _mapper.Map<Address>(dto);
        address.UserId = userId;

        if (!await HasAnyAddressAsync(userId, cancellationToken))
        {
            address.IsDefault = true;
        }

        await _unitOfWork.Repository<Address>().AddAsync(address, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AddressDto>(address);
    }

    public async Task<AddressDto> UpdateAsync(
        Guid userId,
        Guid addressId,
        UpdateAddressDto dto,
        CancellationToken cancellationToken = default)
    {
        var address = await GetOwnedAddressAsync(userId, addressId, cancellationToken);

        if (dto.IsDefault && !address.IsDefault)
        {
            await ClearDefaultAddressesAsync(userId, cancellationToken);
        }

        _mapper.Map(dto, address);
        await _unitOfWork.Repository<Address>().UpdateAsync(address, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AddressDto>(address);
    }

    public async Task DeleteAsync(
        Guid userId,
        Guid addressId,
        CancellationToken cancellationToken = default)
    {
        var address = await GetOwnedAddressAsync(userId, addressId, cancellationToken);
        await _unitOfWork.Repository<Address>().DeleteAsync(address, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (address.IsDefault)
        {
            var remaining = await _unitOfWork.Repository<Address>()
                .FindAsync(a => a.UserId == userId && !a.IsDeleted, cancellationToken);
            var next = remaining.FirstOrDefault();
            if (next is not null)
            {
                next.IsDefault = true;
                await _unitOfWork.Repository<Address>().UpdateAsync(next, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }
    }

    public async Task<AddressDto> SetDefaultAsync(
        Guid userId,
        Guid addressId,
        CancellationToken cancellationToken = default)
    {
        var address = await GetOwnedAddressAsync(userId, addressId, cancellationToken);
        await ClearDefaultAddressesAsync(userId, cancellationToken);

        address.IsDefault = true;
        await _unitOfWork.Repository<Address>().UpdateAsync(address, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<AddressDto>(address);
    }

    private async Task<Address> GetOwnedAddressAsync(
        Guid userId,
        Guid addressId,
        CancellationToken cancellationToken)
    {
        var address = await _unitOfWork.Repository<Address>().GetByIdAsync(addressId, cancellationToken)
            ?? throw new NotFoundException(nameof(Address), addressId);

        if (address.UserId != userId)
        {
            throw new NotFoundException(nameof(Address), addressId);
        }

        return address;
    }

    private async Task ClearDefaultAddressesAsync(Guid userId, CancellationToken cancellationToken)
    {
        var addresses = await _unitOfWork.Repository<Address>()
            .FindAsync(a => a.UserId == userId && a.IsDefault && !a.IsDeleted, cancellationToken);

        foreach (var address in addresses)
        {
            address.IsDefault = false;
            await _unitOfWork.Repository<Address>().UpdateAsync(address, cancellationToken);
        }
    }

    private async Task<bool> HasAnyAddressAsync(Guid userId, CancellationToken cancellationToken) =>
        await _unitOfWork.Repository<Address>()
            .CountAsync(a => a.UserId == userId && !a.IsDeleted, cancellationToken) > 0;
}
