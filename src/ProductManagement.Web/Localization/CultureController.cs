using Microsoft.AspNetCore.Localization;

namespace ProductManagement.Web.Localization;

public static class CultureController
{
    public static IEndpointRouteBuilder MapCultureEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/culture/set", (string? culture, string? redirectUri, HttpContext httpContext) =>
        {
            var selectedCulture = culture is "ar" or "en" ? culture : "en";
            httpContext.Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(selectedCulture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    Path = "/",
                    SameSite = SameSiteMode.Lax
                });

            return Results.LocalRedirect(GetSafeRedirectUri(redirectUri));
        });

        return endpoints;
    }

    private static string GetSafeRedirectUri(string? redirectUri)
    {
        if (string.IsNullOrWhiteSpace(redirectUri))
        {
            return "/";
        }

        if (redirectUri.StartsWith('/') && !redirectUri.StartsWith("//"))
        {
            return redirectUri;
        }

        return "/";
    }
}
