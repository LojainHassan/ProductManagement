using System.Text.RegularExpressions;
using ProductManagement.Domain.Common;
using ProductManagement.Domain.Exceptions;

namespace ProductManagement.Domain.Entities;

public class SystemSettings : BaseEntity
{
    private static readonly Regex HexColor = new("^#(?:[0-9A-Fa-f]{3}|[0-9A-Fa-f]{6})$", RegexOptions.Compiled);

    public string SiteNameEn { get; private set; } = string.Empty;
    public string SiteNameAr { get; private set; } = string.Empty;
    public string? LogoUrl { get; private set; }
    public string? HeaderTextEn { get; private set; }
    public string? HeaderTextAr { get; private set; }
    public string PrimaryTextColor { get; private set; } = "#17324d";
    public string ButtonColor { get; private set; } = "#3d7eff";
    public string BackgroundColor { get; private set; } = "#f4f7fb";
    public string AccentColor { get; private set; } = "#3d7eff";
    public string StoreBackgroundColor { get; private set; } = "#10233f";
    public string FontFamily { get; private set; } = "Segoe UI";
    public int CurrencyId { get; private set; }
    public Currency? Currency { get; private set; }
    public string ConcurrencyStamp { get; private set; } = Guid.NewGuid().ToString("N");

    private SystemSettings()
    {
    }

    public SystemSettings(
        string siteNameEn,
        string siteNameAr,
        string? logoUrl,
        string? headerTextEn,
        string? headerTextAr,
        string primaryTextColor,
        string buttonColor,
        string backgroundColor,
        string accentColor,
        string storeBackgroundColor,
        string fontFamily,
        int currencyId)
    {
        SetDetails(
            siteNameEn,
            siteNameAr,
            logoUrl,
            headerTextEn,
            headerTextAr,
            primaryTextColor,
            buttonColor,
            backgroundColor,
            accentColor,
            storeBackgroundColor,
            fontFamily,
            currencyId);
    }

    public void Update(
        string siteNameEn,
        string siteNameAr,
        string? logoUrl,
        string? headerTextEn,
        string? headerTextAr,
        string primaryTextColor,
        string buttonColor,
        string backgroundColor,
        string accentColor,
        string storeBackgroundColor,
        string fontFamily,
        int currencyId,
        string concurrencyStamp)
    {
        EnsureConcurrency(concurrencyStamp);
        SetDetails(
            siteNameEn,
            siteNameAr,
            logoUrl,
            headerTextEn,
            headerTextAr,
            primaryTextColor,
            buttonColor,
            backgroundColor,
            accentColor,
            storeBackgroundColor,
            fontFamily,
            currencyId);
        RefreshConcurrencyStamp();
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void EnsureConcurrency(string concurrencyStamp)
    {
        if (string.IsNullOrWhiteSpace(concurrencyStamp) ||
            !string.Equals(ConcurrencyStamp, concurrencyStamp.Trim(), StringComparison.Ordinal))
        {
            throw new DomainException("The settings were modified by another user.");
        }
    }

    private void SetDetails(
        string siteNameEn,
        string siteNameAr,
        string? logoUrl,
        string? headerTextEn,
        string? headerTextAr,
        string primaryTextColor,
        string buttonColor,
        string backgroundColor,
        string accentColor,
        string storeBackgroundColor,
        string fontFamily,
        int currencyId)
    {
        if (string.IsNullOrWhiteSpace(siteNameEn))
        {
            throw new DomainException("English site name is required.");
        }

        if (string.IsNullOrWhiteSpace(siteNameAr))
        {
            throw new DomainException("Arabic site name is required.");
        }

        if (string.IsNullOrWhiteSpace(fontFamily))
        {
            throw new DomainException("Font family is required.");
        }

        if (currencyId <= 0)
        {
            throw new DomainException("A currency is required.");
        }

        SiteNameEn = siteNameEn.Trim();
        SiteNameAr = siteNameAr.Trim();
        LogoUrl = NormalizeOptional(logoUrl);
        HeaderTextEn = NormalizeOptional(headerTextEn);
        HeaderTextAr = NormalizeOptional(headerTextAr);
        PrimaryTextColor = NormalizeColor(primaryTextColor, "Primary text color");
        ButtonColor = NormalizeColor(buttonColor, "Button color");
        BackgroundColor = NormalizeColor(backgroundColor, "Background color");
        AccentColor = NormalizeColor(accentColor, "Accent color");
        StoreBackgroundColor = NormalizeColor(storeBackgroundColor, "Store background color");
        FontFamily = fontFamily.Trim();
        CurrencyId = currencyId;
    }

    private void RefreshConcurrencyStamp()
        => ConcurrencyStamp = Guid.NewGuid().ToString("N");

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static string NormalizeColor(string value, string fieldName)
    {
        if (string.IsNullOrWhiteSpace(value) || !HexColor.IsMatch(value.Trim()))
        {
            throw new DomainException($"{fieldName} must be a hex color such as #17324d.");
        }

        return value.Trim().ToLowerInvariant();
    }
}
