using AutoMapper;
using MultiVendorECommerce.Application.DTOs.Categories;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CategoryTreeDto>> GetTreeAsync(
        bool activeOnly = true,
        CancellationToken cancellationToken = default)
    {
        var categories = await _unitOfWork.Categories.FindAsync(
            c => !c.IsDeleted && (!activeOnly || c.IsActive),
            cancellationToken);

        var ordered = categories.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name).ToList();
        var roots = ordered.Where(c => c.ParentCategoryId is null).ToList();

        return roots.Select(r => MapTree(r, ordered)).ToList();
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _unitOfWork.Categories.FindAsync(c => !c.IsDeleted, cancellationToken);
        return _mapper.Map<IReadOnlyList<CategoryDto>>(
            categories.OrderBy(c => c.DisplayOrder).ThenBy(c => c.Name));
    }

    public async Task<CategoryDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Category), id);
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.ParentCategoryId.HasValue)
        {
            _ = await _unitOfWork.Categories.GetByIdAsync(dto.ParentCategoryId.Value, cancellationToken)
                ?? throw new NotFoundException(nameof(Category), dto.ParentCategoryId.Value);
        }

        var category = _mapper.Map<Category>(dto);
        category.Slug = GenerateUniqueSlug(dto.Name, null, await _unitOfWork.Categories.GetAllAsync(cancellationToken));

        await _unitOfWork.Categories.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateAsync(
        Guid id,
        UpdateCategoryDto dto,
        CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Category), id);

        if (dto.ParentCategoryId == id)
        {
            throw new BadRequestException("Category cannot be its own parent.");
        }

        if (dto.ParentCategoryId.HasValue)
        {
            _ = await _unitOfWork.Categories.GetByIdAsync(dto.ParentCategoryId.Value, cancellationToken)
                ?? throw new NotFoundException(nameof(Category), dto.ParentCategoryId.Value);
        }

        _mapper.Map(dto, category);
        category.Slug = GenerateUniqueSlug(dto.Name, category.Id, await _unitOfWork.Categories.GetAllAsync(cancellationToken));

        await _unitOfWork.Categories.UpdateAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<CategoryDto>(category);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Category), id);

        var all = await _unitOfWork.Categories.FindAsync(c => !c.IsDeleted, cancellationToken);
        if (all.Any(c => c.ParentCategoryId == id))
        {
            throw new BadRequestException("Cannot delete a category that has subcategories.");
        }

        var products = await _unitOfWork.Products.FindAsync(p => p.CategoryId == id && !p.IsDeleted, cancellationToken);
        if (products.Count > 0)
        {
            throw new BadRequestException("Cannot delete a category that has products.");
        }

        await _unitOfWork.Categories.DeleteAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static CategoryTreeDto MapTree(Category category, IReadOnlyList<Category> all)
    {
        var dto = new CategoryTreeDto
        {
            Id = category.Id,
            Name = category.Name,
            Slug = category.Slug,
            Description = category.Description,
            ImageUrl = category.ImageUrl,
            ParentCategoryId = category.ParentCategoryId,
            IsActive = category.IsActive,
            DisplayOrder = category.DisplayOrder,
            SubCategories = all
                .Where(c => c.ParentCategoryId == category.Id)
                .OrderBy(c => c.DisplayOrder)
                .ThenBy(c => c.Name)
                .Select(c => MapTree(c, all))
                .ToList()
        };
        return dto;
    }

    private static string GenerateUniqueSlug(string name, Guid? excludeId, IReadOnlyList<Category> existing)
    {
        var baseSlug = name.ToLowerInvariant().Replace(" ", "-").Trim();
        var slug = baseSlug;
        var i = 1;
        while (existing.Any(c => c.Slug == slug && c.Id != excludeId))
        {
            slug = $"{baseSlug}-{i++}";
        }

        return slug;
    }
}
