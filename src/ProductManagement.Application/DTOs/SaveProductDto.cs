using System.ComponentModel.DataAnnotations;
using ProductManagement.Domain.Enums;

namespace ProductManagement.Application.DTOs;

public class SaveProductDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [StringLength(150, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLength")]
    [Display(Name = "FieldName", ResourceType = typeof(ValidationMessages))]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [StringLength(40, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLength")]
    [Display(Name = "FieldSku", ResourceType = typeof(ValidationMessages))]
    public string Sku { get; set; } = string.Empty;

    [StringLength(1000, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLength")]
    [Display(Name = "FieldDescription", ResourceType = typeof(ValidationMessages))]
    public string? Description { get; set; }

    [Range(0, 1_000_000, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Range")]
    [Display(Name = "FieldPrice", ResourceType = typeof(ValidationMessages))]
    public decimal Price { get; set; }

    [Range(0, 1_000_000, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Range")]
    [Display(Name = "FieldStock", ResourceType = typeof(ValidationMessages))]
    public int StockQuantity { get; set; }

    public ProductStatus Status { get; set; } = ProductStatus.Draft;

    [Range(1, int.MaxValue, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Range")]
    [Display(Name = "FieldCategory", ResourceType = typeof(ValidationMessages))]
    public int CategoryId { get; set; }
}
