using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Domain.Interfaces;

namespace ProductManagement.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _unitOfWork.Products.ListWithCategoryAsync(cancellationToken);
        return products.Select(Map).ToList();
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdWithCategoryAsync(id, cancellationToken);
        return product is null ? null : Map(product);
    }

    public async Task<ProductDto> CreateAsync(SaveProductDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureCategoryExistsAsync(dto.CategoryId, cancellationToken);
        await EnsureUniqueSkuAsync(dto.Sku, excludeId: null, cancellationToken);

        var product = new Product(
            dto.Name,
            dto.Sku,
            dto.Description,
            dto.Price,
            dto.StockQuantity,
            dto.Status,
            dto.CategoryId);

        await _unitOfWork.Products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var created = await _unitOfWork.Products.GetByIdWithCategoryAsync(product.Id, cancellationToken)
            ?? product;
        return Map(created);
    }

    public async Task UpdateAsync(int id, SaveProductDto dto, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Product was not found.");

        await EnsureCategoryExistsAsync(dto.CategoryId, cancellationToken);
        await EnsureUniqueSkuAsync(dto.Sku, id, cancellationToken);

        product.Update(
            dto.Name,
            dto.Sku,
            dto.Description,
            dto.Price,
            dto.StockQuantity,
            dto.Status,
            dto.CategoryId);

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Product was not found.");

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureCategoryExistsAsync(int categoryId, CancellationToken cancellationToken)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(categoryId, cancellationToken);
        if (category is null)
        {
            throw new DomainException("The selected category was not found.");
        }
    }

    private async Task EnsureUniqueSkuAsync(string sku, int? excludeId, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.Products.GetBySkuAsync(sku.Trim().ToUpperInvariant(), cancellationToken);
        if (existing is not null && existing.Id != excludeId)
        {
            throw new DomainException("A product with this SKU already exists.");
        }
    }

    internal static ProductDto Map(Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Sku = product.Sku,
        Description = product.Description,
        Price = product.Price,
        StockQuantity = product.StockQuantity,
        Status = product.Status,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name ?? string.Empty
    };
}
