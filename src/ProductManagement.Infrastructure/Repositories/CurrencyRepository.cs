using Microsoft.EntityFrameworkCore;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Interfaces;
using ProductManagement.Infrastructure.Persistence;

namespace ProductManagement.Infrastructure.Repositories;

public class CurrencyRepository : Repository<Currency>, ICurrencyRepository
{
    public CurrencyRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<Currency?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
        => await Set.FirstOrDefaultAsync(x => x.Code == code, cancellationToken);

    public async Task<Currency?> GetDefaultAsync(CancellationToken cancellationToken = default)
        => await Set.FirstOrDefaultAsync(x => x.IsDefault, cancellationToken);

    public async Task<IReadOnlyList<Currency>> ListActiveAsync(CancellationToken cancellationToken = default)
        => await Set.AsNoTracking().Where(x => x.IsActive).ToListAsync(cancellationToken);
}
