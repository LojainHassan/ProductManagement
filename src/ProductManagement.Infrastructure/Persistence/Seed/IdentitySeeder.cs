using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using ProductManagement.Infrastructure.Identity;

namespace ProductManagement.Infrastructure.Persistence.Seed;

public static class IdentitySeeder
{
    public const string DefaultEmail = "nina.v@example.com";
    public const string DefaultPassword = "Admin123!";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken cancellationToken = default)
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var existing = await userManager.FindByEmailAsync(DefaultEmail);
        if (existing is not null)
        {
            return;
        }

        var user = new ApplicationUser
        {
            UserName = DefaultEmail,
            Email = DefaultEmail,
            FullName = "System Admin",
            EmailConfirmed = true,
            CreatedAtUtc = DateTime.UtcNow
        };

        var result = await userManager.CreateAsync(user, DefaultPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to seed the default identity user: {errors}");
        }
    }
}
