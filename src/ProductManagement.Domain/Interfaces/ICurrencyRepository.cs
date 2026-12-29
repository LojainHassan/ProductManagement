using ProductManagement.Domain.Entities;

namespace ProductManagement.Domain.Interfaces;

public interface ICurrencyRepository : IRepository<Currency>
{
    Task<Currency?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
    Task<Currency?> GetDefaultAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Currency>> ListActiveAsync(CancellationToken cancellationToken = default);
}
