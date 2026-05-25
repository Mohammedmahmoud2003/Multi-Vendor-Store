using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore.Storage;
using MultiVendorECommerce.Domain.Common;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Interfaces;
using MultiVendorECommerce.Persistence.Context;

namespace MultiVendorECommerce.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;
    private readonly ConcurrentDictionary<Type, object> _repositories = new();
    private IDbContextTransaction? _transaction;

    public UnitOfWork(ApplicationDbContext context)
    {
        _context = context;
        Sellers = new GenericRepository<Seller>(_context);
        Products = new GenericRepository<Product>(_context);
        Categories = new GenericRepository<Category>(_context);
        Orders = new GenericRepository<Order>(_context);
        Carts = new GenericRepository<Cart>(_context);
        Reviews = new GenericRepository<Review>(_context);
        Coupons = new GenericRepository<Coupon>(_context);
        Payments = new GenericRepository<Payment>(_context);
        Notifications = new GenericRepository<Notification>(_context);
    }

    public IGenericRepository<Seller> Sellers { get; }
    public IGenericRepository<Product> Products { get; }
    public IGenericRepository<Category> Categories { get; }
    public IGenericRepository<Order> Orders { get; }
    public IGenericRepository<Cart> Carts { get; }
    public IGenericRepository<Review> Reviews { get; }
    public IGenericRepository<Coupon> Coupons { get; }
    public IGenericRepository<Payment> Payments { get; }
    public IGenericRepository<Notification> Notifications { get; }

    public IGenericRepository<T> Repository<T>() where T : BaseEntity =>
        (IGenericRepository<T>)_repositories.GetOrAdd(typeof(T), _ => new GenericRepository<T>(_context));

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        await _context.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default) =>
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
        {
            await _transaction.CommitAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _context.Dispose();
    }
}
