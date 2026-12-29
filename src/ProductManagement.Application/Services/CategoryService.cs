using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Domain.Interfaces;

namespace ProductManagement.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _unitOfWork.Categories.ListAsync(cancellationToken);
        var products = await _unitOfWork.Products.ListAsync(cancellationToken);

        return categories
            .OrderBy(c => c.Name)
            .Select(c => Map(c, products.Count(p => p.CategoryId == c.Id)))
            .ToList();
    }

    public async Task<CategoryDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return null;
        }

        var products = await _unitOfWork.Products.ListAsync(cancellationToken);
        return Map(category, products.Count(p => p.CategoryId == category.Id));
    }

    public async Task<CategoryDto> CreateAsync(SaveCategoryDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureUniqueNameAsync(dto.Name, excludeId: null, cancellationToken);

        var category = new Category(dto.Name, dto.Description);
        await _unitOfWork.Categories.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Map(category, 0);
    }

    public async Task UpdateAsync(int id, SaveCategoryDto dto, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Category was not found.");

        await EnsureUniqueNameAsync(dto.Name, id, cancellationToken);
        category.Update(dto.Name, dto.Description);
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Category was not found.");

        if (await _unitOfWork.Categories.HasProductsAsync(id, cancellationToken))
        {
            throw new DomainException("Cannot delete a category that still has products.");
        }

        _unitOfWork.Categories.Remove(category);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureUniqueNameAsync(string name, int? excludeId, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.Categories.GetByNameAsync(name.Trim(), cancellationToken);
        if (existing is not null && existing.Id != excludeId)
        {
            throw new DomainException("A category with this name already exists.");
        }
    }

    private static CategoryDto Map(Category category, int productCount) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Description = category.Description,
        ProductCount = productCount
    };
}
