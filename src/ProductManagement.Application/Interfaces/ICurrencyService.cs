using ProductManagement.Application.DTOs;

namespace ProductManagement.Application.Interfaces;

public interface ICurrencyService
{
    Task<IReadOnlyList<CurrencyDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CurrencyDto>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<CurrencyDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<CurrencyDto?> GetDefaultAsync(CancellationToken cancellationToken = default);
    Task<CurrencyDto> CreateAsync(SaveCurrencyDto dto, CancellationToken cancellationToken = default);
    Task UpdateAsync(int id, SaveCurrencyDto dto, CancellationToken cancellationToken = default);
    Task SetDefaultAsync(int id, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
