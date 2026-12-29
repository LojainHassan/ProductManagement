using System.ComponentModel.DataAnnotations;
using ProductManagement.Domain.Enums;

namespace ProductManagement.Application.DTOs;

public class SaveProductDto
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(40)]
    public string Sku { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Range(0, 1_000_000)]
    public decimal Price { get; set; }

    [Range(0, 1_000_000)]
    public int StockQuantity { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Draft;

    [Range(1, int.MaxValue, ErrorMessage = "A category is required.")]
    public int CategoryId { get; set; }
}
