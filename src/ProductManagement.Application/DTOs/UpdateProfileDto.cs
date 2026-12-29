using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTOs;

public class UpdateProfileDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [StringLength(120, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLength")]
    [Display(Name = "FieldFullName", ResourceType = typeof(ValidationMessages))]
    public string FullName { get; set; } = string.Empty;

    [Phone(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Phone")]
    [StringLength(30, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLength")]
    [Display(Name = "FieldPhoneNumber", ResourceType = typeof(ValidationMessages))]
    public string? PhoneNumber { get; set; }
}
