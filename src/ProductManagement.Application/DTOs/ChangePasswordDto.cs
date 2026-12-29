using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTOs;

public class ChangePasswordDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [DataType(DataType.Password)]
    [Display(Name = "FieldCurrentPassword", ResourceType = typeof(ValidationMessages))]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [StringLength(100, MinimumLength = 8, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLengthMin")]
    [DataType(DataType.Password)]
    [Display(Name = "FieldNewPassword", ResourceType = typeof(ValidationMessages))]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [Compare(nameof(NewPassword), ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Compare")]
    [DataType(DataType.Password)]
    [Display(Name = "FieldConfirmNewPassword", ResourceType = typeof(ValidationMessages))]
    public string ConfirmPassword { get; set; } = string.Empty;
}
