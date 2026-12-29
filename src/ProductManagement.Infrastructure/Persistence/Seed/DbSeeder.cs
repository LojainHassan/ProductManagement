using Microsoft.EntityFrameworkCore;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Enums;
using ProductManagement.Infrastructure.Persistence;

namespace ProductManagement.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        await SeedCurrenciesAndSettingsAsync(context, cancellationToken);

        if (await context.Categories.AnyAsync(cancellationToken))
        {
            return;
        }

        var electronics = new Category("Electronics", "Devices, accessories, and hardware.");
        var office = new Category("Office", "Supplies used by product and engineering teams.");
        var software = new Category("Software", "Licenses and digital tools.");

        context.Categories.AddRange(electronics, office, software);
        await context.SaveChangesAsync(cancellationToken);

        context.Products.AddRange(
            new Product("Wireless Mouse", "PM-MSE-001", "Ergonomic mouse for daily work.", 29.99m, 42, ProductStatus.Active, electronics.Id),
            new Product("USB-C Hub", "PM-HUB-014", "7-in-1 hub for laptops.", 54.50m, 8, ProductStatus.Active, electronics.Id),
            new Product("Notebook Pack", "PM-NB-220", "Pack of 5 dotted notebooks.", 12.00m, 120, ProductStatus.Active, office.Id),
            new Product("Issue Tracker License", "PM-SW-900", "Annual team license.", 199.00m, 25, ProductStatus.Active, software.Id),
            new Product("Prototype Sensor Kit", "PM-SEN-003", "Early hardware kit.", 89.00m, 3, ProductStatus.Draft, electronics.Id));

        await context.SaveChangesAsync(cancellationToken);
    }

    private static async Task SeedCurrenciesAndSettingsAsync(AppDbContext context, CancellationToken cancellationToken)
    {
        if (!await context.Currencies.AnyAsync(cancellationToken))
        {
            context.Currencies.AddRange(
                new Currency("USD", "US Dollar", "دولار أمريكي", "$", 2, 1m, true, true),
                new Currency("SAR", "Saudi Riyal", "ريال سعودي", "ر.س", 2, 3.75m, false, true),
                new Currency("EUR", "Euro", "يورو", "€", 2, 0.92m, false, true));
            await context.SaveChangesAsync(cancellationToken);
        }

        if (await context.SystemSettings.AnyAsync(cancellationToken))
        {
            return;
        }

        var defaultCurrency = await context.Currencies.FirstAsync(x => x.IsDefault, cancellationToken);
        context.SystemSettings.Add(new SystemSettings(
            "Product Management",
            "إدارة المنتجات",
            null,
            "Manage the catalog stored in SQL Server.",
            "إدارة الكتالوج المخزّن في SQL Server.",
            "#17324d",
            "#3d7eff",
            "#f4f7fb",
            "#3d7eff",
            "#10233f",
            "Segoe UI",
            defaultCurrency.Id));
        await context.SaveChangesAsync(cancellationToken);
    }
}
