using System.ComponentModel.DataAnnotations;

namespace ProductManagement.Application.DTOs;

public class SaveCurrencyDto
{
    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [StringLength(3, MinimumLength = 3, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLengthMin")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [StringLength(80, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLength")]
    public string NameEn { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [StringLength(80, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLength")]
    public string NameAr { get; set; } = string.Empty;

    [Required(ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Required")]
    [StringLength(8, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "StringLength")]
    public string Symbol { get; set; } = string.Empty;

    [Range(0, 6, ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Range")]
    public int DecimalPlaces { get; set; } = 2;

    [Range(typeof(decimal), "0.000001", "999999999", ErrorMessageResourceType = typeof(ValidationMessages), ErrorMessageResourceName = "Range")]
    public decimal ExchangeRate { get; set; } = 1m;

    public bool IsDefault { get; set; }
    public bool IsActive { get; set; } = true;
}
