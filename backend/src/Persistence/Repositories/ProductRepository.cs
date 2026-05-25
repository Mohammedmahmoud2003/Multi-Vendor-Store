using Microsoft.EntityFrameworkCore;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Persistence.Context;

namespace MultiVendorECommerce.Persistence.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> SearchAsync(
        ProductFilterQuery filter,
        bool includeInactive,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Products
            .AsNoTracking()
            .Include(p => p.Seller)
            .Include(p => p.Category)
            .Include(p => p.Images.Where(i => !i.IsDeleted))
            .Where(p => !p.IsDeleted);

        if (!includeInactive)
        {
            query = query.Where(p => p.IsActive);
        }

        if (filter.SellerId.HasValue)
        {
            query = query.Where(p => p.SellerId == filter.SellerId.Value);
        }

        if (filter.CategoryId.HasValue)
        {
            var categoryIds = await GetCategoryAndDescendantIdsAsync(filter.CategoryId.Value, cancellationToken);
            query = query.Where(p => categoryIds.Contains(p.CategoryId));
        }

        if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
        {
            var term = filter.SearchTerm.Trim().ToLowerInvariant();
            query = query.Where(p =>
                p.Name.ToLower().Contains(term) ||
                p.Sku.ToLower().Contains(term) ||
                (p.ShortDescription != null && p.ShortDescription.ToLower().Contains(term)));
        }

        if (filter.MinPrice.HasValue)
        {
            query = query.Where(p => p.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            query = query.Where(p => p.Price <= filter.MaxPrice.Value);
        }

        if (filter.MinRating.HasValue)
        {
            query = query.Where(p => p.AverageRating >= filter.MinRating.Value);
        }

        if (filter.IsFeatured == true)
        {
            query = query.Where(p => p.IsFeatured);
        }

        if (filter.InStockOnly)
        {
            query = query.Where(p => p.StockQuantity > 0);
        }

        query = ApplySorting(query, filter);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((filter.PageNumber - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<Product?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _context.Products
            .AsNoTracking()
            .Include(p => p.Seller)
            .Include(p => p.Category)
            .Include(p => p.Images.Where(i => !i.IsDeleted))
            .Include(p => p.Specifications.Where(s => !s.IsDeleted))
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, cancellationToken);

    private static IQueryable<Product> ApplySorting(IQueryable<Product> query, ProductFilterQuery filter)
    {
        var sortBy = filter.SortBy?.Trim().ToLowerInvariant() ?? "createdat";
        var desc = filter.SortDescending;

        return sortBy switch
        {
            "name" => desc ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name),
            "price" => desc ? query.OrderByDescending(p => p.Price) : query.OrderBy(p => p.Price),
            "rating" => desc ? query.OrderByDescending(p => p.AverageRating) : query.OrderBy(p => p.AverageRating),
            _ => desc ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt)
        };
    }

    private async Task<List<Guid>> GetCategoryAndDescendantIdsAsync(Guid categoryId, CancellationToken cancellationToken)
    {
        var categories = await _context.Categories
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .Select(c => new { c.Id, c.ParentCategoryId })
            .ToListAsync(cancellationToken);

        var result = new HashSet<Guid> { categoryId };
        var added = true;
        while (added)
        {
            added = false;
            foreach (var cat in categories.Where(c => c.ParentCategoryId.HasValue && result.Contains(c.ParentCategoryId.Value)))
            {
                if (result.Add(cat.Id))
                {
                    added = true;
                }
            }
        }

        return result.ToList();
    }
}
