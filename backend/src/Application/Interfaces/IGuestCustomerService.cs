namespace MultiVendorECommerce.Application.Interfaces;

public interface IGuestCustomerService
{
    Task<Guid> GetOrCreateCustomerAsync(
        string email,
        string firstName,
        string lastName,
        CancellationToken cancellationToken = default);
}
