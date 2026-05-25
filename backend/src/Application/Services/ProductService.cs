using AutoMapper;
using MultiVendorECommerce.Application.Common;
using MultiVendorECommerce.Application.DTOs.Products;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IProductRepository _productRepository;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unitOfWork, IProductRepository productRepository, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _productRepository = productRepository;
        _mapper = mapper;
    }

    public async Task<PaginatedResult<ProductDto>> SearchAsync(
        ProductFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var (items, total) = await _productRepository.SearchAsync(query, includeInactive: false, cancellationToken);
        var dtos = items.Select(MapToProductDto).ToList();
        return PaginatedResult<ProductDto>.Create(dtos, total, query.PageNumber, query.PageSize);
    }

    public async Task<ProductDetailDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), id);

        if (!product.IsActive)
        {
            throw new NotFoundException(nameof(Product), id);
        }

        return MapToDetailDto(product);
    }

    public async Task<ProductDetailDto> GetDetailForManagementAsync(
        Guid userId,
        Guid id,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), id);

        if (!isAdmin)
        {
            var seller = await GetSellerForUserAsync(userId, cancellationToken);
            if (product.SellerId != seller.Id)
            {
                throw new NotFoundException(nameof(Product), id);
            }
        }

        return MapToDetailDto(product);
    }

    public async Task<PaginatedResult<ProductDto>> GetMyProductsAsync(
        Guid userId,
        ProductFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var seller = await GetSellerForUserAsync(userId, cancellationToken);
        query.SellerId = seller.Id;
        var (items, total) = await _productRepository.SearchAsync(query, includeInactive: true, cancellationToken);
        var dtos = items.Select(MapToProductDto).ToList();
        return PaginatedResult<ProductDto>.Create(dtos, total, query.PageNumber, query.PageSize);
    }

    public async Task<PaginatedResult<ProductDto>> GetAllForAdminAsync(
        ProductFilterQuery query,
        CancellationToken cancellationToken = default)
    {
        var (items, total) = await _productRepository.SearchAsync(query, includeInactive: true, cancellationToken);
        var dtos = items.Select(MapToProductDto).ToList();
        return PaginatedResult<ProductDto>.Create(dtos, total, query.PageNumber, query.PageSize);
    }

    public async Task<ProductDetailDto> CreateAsync(
        Guid userId,
        CreateProductDto dto,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var seller = isAdmin
            ? await ResolveSellerForAdminCreateAsync(dto, cancellationToken)
            : await GetApprovedSellerForUserAsync(userId, cancellationToken);

        await EnsureCategoryExistsAsync(dto.CategoryId, cancellationToken);
        await EnsureSkuUniqueAsync(dto.Sku, null, cancellationToken);

        var product = _mapper.Map<Product>(dto);
        product.SellerId = seller.Id;
        product.Slug = await GenerateUniqueProductSlugAsync(dto.Name, null, cancellationToken);
        product.IsActive = true;

        await _unitOfWork.Products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await AddSpecificationsAsync(product.Id, dto.Specifications, cancellationToken);

        var created = await _productRepository.GetWithDetailsAsync(product.Id, cancellationToken);
        return MapToDetailDto(created!);
    }

    public async Task<ProductDetailDto> UpdateAsync(
        Guid userId,
        Guid productId,
        UpdateProductDto dto,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductForMutationAsync(userId, productId, isAdmin, cancellationToken);

        await EnsureCategoryExistsAsync(dto.CategoryId, cancellationToken);
        await EnsureSkuUniqueAsync(dto.Sku, product.Id, cancellationToken);

        product.CategoryId = dto.CategoryId;
        product.Name = dto.Name.Trim();
        product.ShortDescription = dto.ShortDescription?.Trim();
        product.Description = dto.Description?.Trim();
        product.Sku = dto.Sku.Trim();
        product.Price = dto.Price;
        product.CompareAtPrice = dto.CompareAtPrice;
        product.StockQuantity = dto.StockQuantity;
        product.LowStockThreshold = dto.LowStockThreshold;
        product.IsActive = dto.IsActive;
        product.IsFeatured = dto.IsFeatured;
        product.Slug = await GenerateUniqueProductSlugAsync(dto.Name, product.Id, cancellationToken);

        await _unitOfWork.Products.UpdateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await ReplaceSpecificationsAsync(product.Id, dto.Specifications, cancellationToken);

        var updated = await _productRepository.GetWithDetailsAsync(product.Id, cancellationToken);
        return MapToDetailDto(updated!);
    }

    public async Task DeleteAsync(
        Guid userId,
        Guid productId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductForMutationAsync(userId, productId, isAdmin, cancellationToken);
        await _unitOfWork.Products.DeleteAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<ProductDetailDto> UpdateInventoryAsync(
        Guid userId,
        Guid productId,
        UpdateInventoryDto dto,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var product = await GetProductForMutationAsync(userId, productId, isAdmin, cancellationToken);
        product.StockQuantity = dto.StockQuantity;
        product.LowStockThreshold = dto.LowStockThreshold;

        await _unitOfWork.Products.UpdateAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var updated = await _productRepository.GetWithDetailsAsync(product.Id, cancellationToken);
        return MapToDetailDto(updated!);
    }

    public async Task<ProductImageDto> AddImageAsync(
        Guid userId,
        Guid productId,
        string imageUrl,
        string? altText,
        bool isPrimary,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        _ = await GetProductForMutationAsync(userId, productId, isAdmin, cancellationToken);

        if (isPrimary)
        {
            var existing = await _unitOfWork.Repository<ProductImage>()
                .FindAsync(i => i.ProductId == productId && i.IsPrimary && !i.IsDeleted, cancellationToken);
            foreach (var img in existing)
            {
                img.IsPrimary = false;
                await _unitOfWork.Repository<ProductImage>().UpdateAsync(img, cancellationToken);
            }
        }

        var images = await _unitOfWork.Repository<ProductImage>()
            .FindAsync(i => i.ProductId == productId && !i.IsDeleted, cancellationToken);

        var image = new ProductImage
        {
            ProductId = productId,
            ImageUrl = imageUrl,
            AltText = altText,
            IsPrimary = isPrimary || images.Count == 0,
            DisplayOrder = images.Count
        };

        await _unitOfWork.Repository<ProductImage>().AddAsync(image, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ProductImageDto>(image);
    }

    public async Task DeleteImageAsync(
        Guid userId,
        Guid imageId,
        bool isAdmin,
        CancellationToken cancellationToken = default)
    {
        var image = await _unitOfWork.Repository<ProductImage>().GetByIdAsync(imageId, cancellationToken)
            ?? throw new NotFoundException(nameof(ProductImage), imageId);

        _ = await GetProductForMutationAsync(userId, image.ProductId, isAdmin, cancellationToken);

        await _unitOfWork.Repository<ProductImage>().DeleteAsync(image, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Seller> GetSellerForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var sellers = await _unitOfWork.Sellers.FindAsync(s => s.UserId == userId, cancellationToken);
        return sellers.FirstOrDefault()
            ?? throw new NotFoundException("Seller profile for user", userId);
    }

    private async Task<Seller> GetApprovedSellerForUserAsync(Guid userId, CancellationToken cancellationToken)
    {
        var seller = await GetSellerForUserAsync(userId, cancellationToken);
        if (!seller.IsApproved || !seller.IsActive)
        {
            throw new BadRequestException("Seller account is not approved or active.");
        }

        return seller;
    }

    private async Task<Seller> ResolveSellerForAdminCreateAsync(
        CreateProductDto dto,
        CancellationToken cancellationToken)
    {
        if (dto.SellerId.HasValue)
        {
            var seller = await _unitOfWork.Sellers.GetByIdAsync(dto.SellerId.Value, cancellationToken)
                ?? throw new NotFoundException(nameof(Seller), dto.SellerId.Value);
            return seller;
        }

        var sellers = await _unitOfWork.Sellers.FindAsync(s => s.IsActive, cancellationToken);
        return sellers.FirstOrDefault()
            ?? throw new BadRequestException("No active seller exists to assign the product.");
    }

    private async Task<Product> GetProductForMutationAsync(
        Guid userId,
        Guid productId,
        bool isAdmin,
        CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(productId, cancellationToken)
            ?? throw new NotFoundException(nameof(Product), productId);

        if (!isAdmin)
        {
            var seller = await GetSellerForUserAsync(userId, cancellationToken);
            if (product.SellerId != seller.Id)
            {
                throw new NotFoundException(nameof(Product), productId);
            }
        }

        return product;
    }

    private async Task EnsureCategoryExistsAsync(Guid categoryId, CancellationToken cancellationToken)
    {
        var exists = await _unitOfWork.Categories.ExistsAsync(categoryId, cancellationToken);
        if (!exists)
        {
            throw new NotFoundException(nameof(Category), categoryId);
        }
    }

    private async Task EnsureSkuUniqueAsync(string sku, Guid? excludeProductId, CancellationToken cancellationToken)
    {
        var products = await _unitOfWork.Products.FindAsync(
            p => p.Sku == sku.Trim() && !p.IsDeleted,
            cancellationToken);

        if (products.Any(p => p.Id != excludeProductId))
        {
            throw new BadRequestException($"SKU '{sku}' is already in use.");
        }
    }

    private async Task<string> GenerateUniqueProductSlugAsync(
        string name,
        Guid? excludeId,
        CancellationToken cancellationToken)
    {
        var baseSlug = name.ToLowerInvariant().Replace(" ", "-").Trim();
        var slug = baseSlug;
        var i = 1;
        var all = await _unitOfWork.Products.FindAsync(p => !p.IsDeleted, cancellationToken);

        while (all.Any(p => p.Slug == slug && p.Id != excludeId))
        {
            slug = $"{baseSlug}-{i++}";
        }

        return slug;
    }

    private async Task AddSpecificationsAsync(
        Guid productId,
        IReadOnlyList<ProductSpecificationInputDto> specs,
        CancellationToken cancellationToken)
    {
        foreach (var spec in specs)
        {
            await _unitOfWork.Repository<ProductSpecification>().AddAsync(new ProductSpecification
            {
                ProductId = productId,
                Name = spec.Name.Trim(),
                Value = spec.Value.Trim(),
                DisplayOrder = spec.DisplayOrder
            }, cancellationToken);
        }

        if (specs.Count > 0)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }

    private async Task ReplaceSpecificationsAsync(
        Guid productId,
        IReadOnlyList<ProductSpecificationInputDto> specs,
        CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.Repository<ProductSpecification>()
            .FindAsync(s => s.ProductId == productId && !s.IsDeleted, cancellationToken);

        foreach (var item in existing)
        {
            await _unitOfWork.Repository<ProductSpecification>().DeleteAsync(item, cancellationToken);
        }

        await AddSpecificationsAsync(productId, specs, cancellationToken);
    }

    private static ProductDto MapToProductDto(Product product)
    {
        var primaryImage = product.Images?
            .Where(i => !i.IsDeleted)
            .OrderByDescending(i => i.IsPrimary)
            .ThenBy(i => i.DisplayOrder)
            .FirstOrDefault();

        return new ProductDto
        {
            Id = product.Id,
            SellerId = product.SellerId,
            SellerName = product.Seller?.StoreName ?? string.Empty,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? string.Empty,
            Name = product.Name,
            Slug = product.Slug,
            Description = product.Description,
            Sku = product.Sku,
            Price = product.Price,
            CompareAtPrice = product.CompareAtPrice,
            StockQuantity = product.StockQuantity,
            LowStockThreshold = product.LowStockThreshold,
            IsActive = product.IsActive,
            IsFeatured = product.IsFeatured,
            PrimaryImageUrl = primaryImage?.ImageUrl,
            AverageRating = product.AverageRating,
            ReviewCount = product.ReviewCount,
            TotalSold = product.TotalSold
        };
    }

    private static ProductDetailDto MapToDetailDto(Product product)
    {
        var dto = new ProductDetailDto
        {
            Id = product.Id,
            SellerId = product.SellerId,
            SellerName = product.Seller?.StoreName ?? string.Empty,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? string.Empty,
            Name = product.Name,
            Slug = product.Slug,
            Description = product.Description,
            ShortDescription = product.ShortDescription,
            Sku = product.Sku,
            Price = product.Price,
            CompareAtPrice = product.CompareAtPrice,
            StockQuantity = product.StockQuantity,
            LowStockThreshold = product.LowStockThreshold,
            IsActive = product.IsActive,
            IsFeatured = product.IsFeatured,
            AverageRating = product.AverageRating,
            ReviewCount = product.ReviewCount,
            TotalSold = product.TotalSold,
            PrimaryImageUrl = product.Images?
                .Where(i => !i.IsDeleted)
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.DisplayOrder)
                .Select(i => i.ImageUrl)
                .FirstOrDefault(),
            Images = product.Images?
                .Where(i => !i.IsDeleted)
                .OrderByDescending(i => i.IsPrimary)
                .ThenBy(i => i.DisplayOrder)
                .Select(i => new ProductImageDto
                {
                    Id = i.Id,
                    ImageUrl = i.ImageUrl,
                    AltText = i.AltText,
                    IsPrimary = i.IsPrimary,
                    DisplayOrder = i.DisplayOrder
                }).ToList() ?? [],
            Specifications = product.Specifications?
                .Where(s => !s.IsDeleted)
                .OrderBy(s => s.DisplayOrder)
                .Select(s => new ProductSpecificationDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Value = s.Value,
                    DisplayOrder = s.DisplayOrder
                }).ToList() ?? []
        };
        return dto;
    }
}
