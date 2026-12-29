using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Infrastructure.Identity;
using ProductManagement.Web;
using ProductManagement.Web.Localization;

namespace ProductManagement.Web.Components.Account;

public partial class Register
{
    private RegisterDto? _input;

    [Inject]
    private IAccountService AccountService { get; set; } = default!;

    [Inject]
    private SignInManager<ApplicationUser> SignInManager { get; set; } = default!;

    [Inject]
    private UserManager<ApplicationUser> UserManager { get; set; } = default!;

    [Inject]
    private NavigationManager Navigation { get; set; } = default!;

    [Inject]
    private IStringLocalizer<SharedResources> Localizer { get; set; } = default!;

    [SupplyParameterFromForm]
    private RegisterDto Input
    {
        get => _input ??= new();
        set => _input = value;
    }

    private List<string> Errors { get; } = [];

    private async Task RegisterAsync()
    {
        Errors.Clear();
        var result = await AccountService.RegisterAsync(Input);
        if (!result.Succeeded || string.IsNullOrWhiteSpace(result.UserId))
        {
            Errors.AddRange(result.Errors.Select(error => ErrorLocalizer.Translate(Localizer, error)));
            return;
        }

        var user = await UserManager.FindByIdAsync(result.UserId);
        if (user is null)
        {
            Errors.Add(Localizer["SignInFailed"]);
            return;
        }

        await SignInManager.SignInAsync(user, isPersistent: false);
        Navigation.NavigateTo("/", forceLoad: true);
    }
}
