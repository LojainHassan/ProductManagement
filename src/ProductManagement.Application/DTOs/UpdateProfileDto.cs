using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTOs;

public class UpdateProfileDto
{
    [Required]
    [StringLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Phone]
    [StringLength(30)]
    public string? PhoneNumber { get; set; }
}
