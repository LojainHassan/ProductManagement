namespace ProductManagement.Domain.Interfaces;

public interface IUnitOfWork
{
    IProductRepository Products { get; }
    ICategoryRepository Categories { get; }
    ICurrencyRepository Currencies { get; }
    ISystemSettingsRepository Settings { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
