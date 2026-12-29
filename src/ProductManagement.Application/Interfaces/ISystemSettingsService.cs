using ProductManagement.Application.DTOs;

namespace ProductManagement.Application.Interfaces;

public interface ISystemSettingsService
{
    Task<SystemSettingsDto> GetAsync(CancellationToken cancellationToken = default);
    Task<SystemSettingsDto> UpdateAsync(SaveSystemSettingsDto dto, CancellationToken cancellationToken = default);
}
