using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using ProductManagement.Web;

namespace ProductManagement.Web.Components.Layout;

public partial class AuthLayout
{
    [Inject]
    private IStringLocalizer<SharedResources> Localizer { get; set; } = default!;
}
