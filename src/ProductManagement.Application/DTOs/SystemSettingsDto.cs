namespace ProductManagement.Application.DTOs;

public class SystemSettingsDto
{
    public int Id { get; set; }
    public string SiteNameEn { get; set; } = string.Empty;
    public string SiteNameAr { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public string? HeaderTextEn { get; set; }
    public string? HeaderTextAr { get; set; }
    public string PrimaryTextColor { get; set; } = string.Empty;
    public string ButtonColor { get; set; } = string.Empty;
    public string BackgroundColor { get; set; } = string.Empty;
    public string AccentColor { get; set; } = string.Empty;
    public string StoreBackgroundColor { get; set; } = string.Empty;
    public string FontFamily { get; set; } = string.Empty;
    public int CurrencyId { get; set; }
    public string? CurrencyCode { get; set; }
    public string ConcurrencyStamp { get; set; } = string.Empty;
}
