namespace MultiVendorECommerce.Application.Interfaces;

public interface IUserLookupService
{
    Task<(string Email, string DisplayName)> GetUserContactAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyDictionary<Guid, (string Email, string DisplayName)>> GetUsersContactAsync(
        IEnumerable<Guid> userIds,
        CancellationToken cancellationToken = default);
}
