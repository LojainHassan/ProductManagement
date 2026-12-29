using ProductManagement.Application.DTOs;

namespace ProductManagement.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> GetAsync(CancellationToken cancellationToken = default);
}
