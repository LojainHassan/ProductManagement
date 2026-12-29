using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTOs;

public class SaveCategoryDto
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}
