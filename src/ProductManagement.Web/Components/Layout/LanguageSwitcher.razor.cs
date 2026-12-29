using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ProductManagement.Web;

namespace ProductManagement.Web.Components.Layout;

public partial class LanguageSwitcher
{
    [Inject]
    private IStringLocalizer<SharedResources> Localizer { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    private string CurrentCulture => CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;

    private string Css(string culture) => CurrentCulture == culture ? "active" : string.Empty;

    private string BuildUrl(string culture)
    {
        var relativePath = Navigation.ToBaseRelativePath(Navigation.Uri);
        var redirectUri = string.IsNullOrWhiteSpace(relativePath) ? "/" : $"/{relativePath}";
        return $"/culture/set?culture={culture}&redirectUri={Uri.EscapeDataString(redirectUri)}";
    }
}
