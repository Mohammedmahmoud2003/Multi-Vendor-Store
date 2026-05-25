using MultiVendorECommerce.Persistence.Seeders;

namespace MultiVendorECommerce.Infrastructure.Data;

public static class DbInitializer
{
    public static Task SeedAsync(IServiceProvider serviceProvider) =>
        DatabaseSeeder.SeedAsync(serviceProvider);
}
