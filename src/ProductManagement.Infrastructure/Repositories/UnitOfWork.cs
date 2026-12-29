using ProductManagement.Domain.Interfaces;
using ProductManagement.Infrastructure.Persistence;

namespace ProductManagement.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(
        AppDbContext context,
        IProductRepository products,
        ICategoryRepository categories,
        ICurrencyRepository currencies,
        ISystemSettingsRepository settings)
    {
        _context = context;
        Products = products;
        Categories = categories;
        Currencies = currencies;
        Settings = settings;
    }

    public IProductRepository Products { get; }
    public ICategoryRepository Categories { get; }
    public ICurrencyRepository Currencies { get; }
    public ISystemSettingsRepository Settings { get; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _context.SaveChangesAsync(cancellationToken);
}
