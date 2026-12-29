using ProductManagement.Domain.Entities;

namespace ProductManagement.Domain.Interfaces;

public interface ISystemSettingsRepository : IRepository<SystemSettings>
{
    Task<SystemSettings?> GetCurrentAsync(CancellationToken cancellationToken = default);
}
