using AutoMapper;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Interfaces;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Exceptions;
using ProductManagement.Domain.Interfaces;

namespace ProductManagement.Application.Services;

public class SystemSettingsService : ISystemSettingsService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SystemSettingsService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<SystemSettingsDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var settings = await _unitOfWork.Settings.GetCurrentAsync(cancellationToken)
            ?? throw new DomainException("System settings were not found.");

        return _mapper.Map<SystemSettingsDto>(settings);
    }

    public async Task<SystemSettingsDto> UpdateAsync(SaveSystemSettingsDto dto, CancellationToken cancellationToken = default)
    {
        var settings = await _unitOfWork.Settings.GetCurrentAsync(cancellationToken)
            ?? throw new DomainException("System settings were not found.");

        var currency = await _unitOfWork.Currencies.GetByIdAsync(dto.CurrencyId, cancellationToken)
            ?? throw new DomainException("Currency was not found.");

        if (!currency.IsActive)
        {
            throw new DomainException("The selected currency is inactive.");
        }

        settings.Update(
            dto.SiteNameEn,
            dto.SiteNameAr,
            dto.LogoUrl,
            dto.HeaderTextEn,
            dto.HeaderTextAr,
            dto.PrimaryTextColor,
            dto.ButtonColor,
            dto.BackgroundColor,
            dto.AccentColor,
            dto.StoreBackgroundColor,
            dto.FontFamily,
            dto.CurrencyId,
            dto.ConcurrencyStamp);

        _unitOfWork.Settings.Update(settings);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        settings = await _unitOfWork.Settings.GetCurrentAsync(cancellationToken) ?? settings;
        return _mapper.Map<SystemSettingsDto>(settings);
    }
}
