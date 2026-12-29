using AutoMapper;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Domain.Interfaces;

namespace ProductManagement.Application.Services;

public class CurrencyService : ICurrencyService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CurrencyService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<CurrencyDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var currencies = await _unitOfWork.Currencies.ListAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<CurrencyDto>>(currencies.OrderByDescending(c => c.IsDefault).ThenBy(c => c.Code).ToList());
    }

    public async Task<IReadOnlyList<CurrencyDto>> GetActiveAsync(CancellationToken cancellationToken = default)
    {
        var currencies = await _unitOfWork.Currencies.ListActiveAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<CurrencyDto>>(currencies.OrderByDescending(c => c.IsDefault).ThenBy(c => c.Code).ToList());
    }

    public async Task<CurrencyDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var currency = await _unitOfWork.Currencies.GetByIdAsync(id, cancellationToken);
        return currency is null ? null : _mapper.Map<CurrencyDto>(currency);
    }

    public async Task<CurrencyDto?> GetDefaultAsync(CancellationToken cancellationToken = default)
    {
        var currency = await _unitOfWork.Currencies.GetDefaultAsync(cancellationToken);
        return currency is null ? null : _mapper.Map<CurrencyDto>(currency);
    }

    public async Task<CurrencyDto> CreateAsync(SaveCurrencyDto dto, CancellationToken cancellationToken = default)
    {
        await EnsureUniqueCodeAsync(dto.Code, excludeId: null, cancellationToken);

        var makeDefault = dto.IsDefault || await _unitOfWork.Currencies.GetDefaultAsync(cancellationToken) is null;
        if (makeDefault)
        {
            await ClearDefaultAsync(cancellationToken);
        }

        var currency = new Currency(
            dto.Code,
            dto.NameEn,
            dto.NameAr,
            dto.Symbol,
            dto.DecimalPlaces,
            dto.ExchangeRate,
            makeDefault,
            dto.IsActive || makeDefault);

        await _unitOfWork.Currencies.AddAsync(currency, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return _mapper.Map<CurrencyDto>(currency);
    }

    public async Task UpdateAsync(int id, SaveCurrencyDto dto, CancellationToken cancellationToken = default)
    {
        var currency = await _unitOfWork.Currencies.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Currency was not found.");

        await EnsureUniqueCodeAsync(dto.Code, id, cancellationToken);

        if (currency.IsDefault && !dto.IsActive)
        {
            throw new DomainException("The default currency must stay active.");
        }

        currency.Update(dto.Code, dto.NameEn, dto.NameAr, dto.Symbol, dto.DecimalPlaces, dto.ExchangeRate, dto.IsActive);
        _unitOfWork.Currencies.Update(currency);

        if (dto.IsDefault && !currency.IsDefault)
        {
            await ClearDefaultAsync(cancellationToken);
            currency.MarkAsDefault();
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task SetDefaultAsync(int id, CancellationToken cancellationToken = default)
    {
        var currency = await _unitOfWork.Currencies.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Currency was not found.");

        await ClearDefaultAsync(cancellationToken);
        currency.MarkAsDefault();
        _unitOfWork.Currencies.Update(currency);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var currency = await _unitOfWork.Currencies.GetByIdAsync(id, cancellationToken)
            ?? throw new DomainException("Currency was not found.");

        if (currency.IsDefault)
        {
            throw new DomainException("The default currency cannot be deleted.");
        }

        var settings = await _unitOfWork.Settings.GetCurrentAsync(cancellationToken);
        if (settings?.CurrencyId == id)
        {
            throw new DomainException("Cannot delete the currency selected in system settings.");
        }

        _unitOfWork.Currencies.Remove(currency);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureUniqueCodeAsync(string code, int? excludeId, CancellationToken cancellationToken)
    {
        var existing = await _unitOfWork.Currencies.GetByCodeAsync(code.Trim().ToUpperInvariant(), cancellationToken);
        if (existing is not null && existing.Id != excludeId)
        {
            throw new DomainException("A currency with this code already exists.");
        }
    }

    private async Task ClearDefaultAsync(CancellationToken cancellationToken)
    {
        var currentDefault = await _unitOfWork.Currencies.GetDefaultAsync(cancellationToken);
        if (currentDefault is null)
        {
            return;
        }

        var tracked = await _unitOfWork.Currencies.GetByIdAsync(currentDefault.Id, cancellationToken);
        if (tracked is null)
        {
            return;
        }

        tracked.ClearDefault();
        _unitOfWork.Currencies.Update(tracked);
    }
}
