using ProductManagement.Domain.Common;
using ProductManagement.Domain.Enums;
using ProductManagement.Domain.Exceptions;

namespace ProductManagement.Domain.Entities;

public class Product : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int StockQuantity { get; private set; }
    public ProductStatus Status { get; private set; }
    public int CategoryId { get; private set; }
    public Category Category { get; private set; } = null!;

    private Product()
    {
    }

    public Product(
        string name,
        string sku,
        string? description,
        decimal price,
        int stockQuantity,
        ProductStatus status,
        int categoryId)
    {
        SetDetails(name, sku, description, price, stockQuantity, status, categoryId);
    }

    public void Update(
        string name,
        string sku,
        string? description,
        decimal price,
        int stockQuantity,
        ProductStatus status,
        int categoryId)
    {
        SetDetails(name, sku, description, price, stockQuantity, status, categoryId);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void SetDetails(
        string name,
        string sku,
        string? description,
        decimal price,
        int stockQuantity,
        ProductStatus status,
        int categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Product name is required.");
        }

        if (string.IsNullOrWhiteSpace(sku))
        {
            throw new DomainException("SKU is required.");
        }

        if (price < 0)
        {
            throw new DomainException("Price cannot be negative.");
        }

        if (stockQuantity < 0)
        {
            throw new DomainException("Stock quantity cannot be negative.");
        }

        if (categoryId <= 0)
        {
            throw new DomainException("A category is required.");
        }

        Name = name.Trim();
        Sku = sku.Trim().ToUpperInvariant();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
        Price = decimal.Round(price, 2);
        StockQuantity = stockQuantity;
        Status = status;
        CategoryId = categoryId;
    }
}
