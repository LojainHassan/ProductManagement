using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTOs;

public class SaveCategoryDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [StringLength(100, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLength")]
    [Display(Name = "FieldName", ResourceType = typeof(ValidationMessages))]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLength")]
    [Display(Name = "FieldDescription", ResourceType = typeof(ValidationMessages))]
    public string? Description { get; set; }
}
