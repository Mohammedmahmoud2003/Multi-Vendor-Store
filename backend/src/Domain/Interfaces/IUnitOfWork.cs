using MultiVendorECommerce.Domain.Common;
using MultiVendorECommerce.Domain.Entities;

namespace MultiVendorECommerce.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IGenericRepository<T> Repository<T>() where T : BaseEntity;
    IGenericRepository<Seller> Sellers { get; }
    IGenericRepository<Product> Products { get; }
    IGenericRepository<Category> Categories { get; }
    IGenericRepository<Order> Orders { get; }
    IGenericRepository<Cart> Carts { get; }
    IGenericRepository<Review> Reviews { get; }
    IGenericRepository<Coupon> Coupons { get; }
    IGenericRepository<Payment> Payments { get; }
    IGenericRepository<Notification> Notifications { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
