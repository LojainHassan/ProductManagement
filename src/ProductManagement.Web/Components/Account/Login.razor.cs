using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using ProductManagement.Application.DTOs;
using ProductManagement.Infrastructure.Identity;
using ProductManagement.Web;

namespace ProductManagement.Web.Components.Account;

public partial class Login
{
    private LoginDto? _input;

    [Inject]
    private SignInManager<ApplicationUser> SignInManager { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SharedResources> Localizer { get; set; } = default!;

    [SupplyParameterFromForm]
    private LoginDto Input
    {
        get => _input ??= new();
        set => _input = value;
    }

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    private string? ErrorMessage { get; set; }

    private async Task LoginAsync()
    {
        var result = await SignInManager.PasswordSignInAsync(
            Input.Email.Trim(),
            Input.Password,
            Input.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            Navigation.NavigateTo(GetSafeReturnUrl(), forceLoad: true);
            return;
        }

        ErrorMessage = result.IsLockedOut
            ? Localizer["AccountLocked"]
            : Localizer["InvalidCredentials"];
    }

    private string GetSafeReturnUrl()
    {
        if (string.IsNullOrWhiteSpace(ReturnUrl))
        {
            return "/";
        }

        if (Uri.TryCreate(ReturnUrl, UriKind.Relative, out _) && ReturnUrl.StartsWith('/') && !ReturnUrl.StartsWith("//"))
        {
            return ReturnUrl;
        }

        return "/";
    }
}
