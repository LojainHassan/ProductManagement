using ProductManagement.Domain.Common;
using ProductManagement.Domain.Exceptions;

namespace ProductManagement.Domain.Entities;

public class Category : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public ICollection<Product> Products { get; private set; } = new List<Product>();

    private Category()
    {
    }

    public Category(string name, string? description)
    {
        SetDetails(name, description);
    }

    public void Update(string name, string? description)
    {
        SetDetails(name, description);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void SetDetails(string name, string? description)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Category name is required.");
        }

        Name = name.Trim();
        Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
    }
}
