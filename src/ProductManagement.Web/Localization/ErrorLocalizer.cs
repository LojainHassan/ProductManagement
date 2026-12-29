using Microsoft.Extensions.Localization;

namespace ProductManagement.Web.Localization;

public static class ErrorLocalizer
{
    public static string Translate(IStringLocalizer localizer, string message)
    {
        var localized = localizer[$"Error.{message}"];
        return localized.ResourceNotFound ? message : localized.Value;
    }

    public static string TranslateMany(IStringLocalizer localizer, IEnumerable<string> messages)
        => string.Join(" ", messages.Select(message => Translate(localizer, message)));
}
