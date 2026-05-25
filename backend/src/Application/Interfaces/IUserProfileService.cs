using MultiVendorECommerce.Application.DTOs.Users;

namespace MultiVendorECommerce.Application.Interfaces;

public interface IUserProfileService
{
    Task<ProfileDto> GetProfileAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto, CancellationToken cancellationToken = default);
    Task<ProfileDto> UpdateProfileImageAsync(Guid userId, string imageUrl, CancellationToken cancellationToken = default);
    Task<ProfileDto> RequestVendorAsync(Guid userId, CreateVendorRequestDto dto, CancellationToken cancellationToken = default);
}
