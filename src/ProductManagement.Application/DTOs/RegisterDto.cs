using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTOs;

public class RegisterDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [StringLength(120, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLength")]
    [Display(Name = "FieldFullName", ResourceType = typeof(ValidationMessages))]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [EmailAddress(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Email")]
    [Display(Name = "FieldEmail", ResourceType = typeof(ValidationMessages))]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [StringLength(100, MinimumLength = 8, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLengthMin")]
    [DataType(DataType.Password)]
    [Display(Name = "FieldPassword", ResourceType = typeof(ValidationMessages))]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [Compare(nameof(Password), ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Compare")]
    [DataType(DataType.Password)]
    [Display(Name = "FieldConfirmPassword", ResourceType = typeof(ValidationMessages))]
    public string ConfirmPassword { get; set; } = string.Empty;
}
