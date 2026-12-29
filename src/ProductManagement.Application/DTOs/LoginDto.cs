using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTOs;

public class LoginDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [EmailAddress(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Email")]
    [Display(Name = "FieldEmail", ResourceType = typeof(ValidationMessages))]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [DataType(DataType.Password)]
    [Display(Name = "FieldPassword", ResourceType = typeof(ValidationMessages))]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}
