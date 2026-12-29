using Microsoft.EntityFrameworkCore;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Interfaces;
using ProductManagement.Infrastructure.Persistence;

namespace ProductManagement.Infrastructure.Repositories;

public class SystemSettingsRepository : Repository<SystemSettings>, ISystemSettingsRepository
{
    public SystemSettingsRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<SystemSettings?> GetCurrentAsync(CancellationToken cancellationToken = default)
        => await Set.Include(x => x.Currency).OrderBy(x => x.Id).FirstOrDefaultAsync(cancellationToken);
}
