using ProductManagement.Domain.Common;
using ProductManagement.Domain.Exceptions;

namespace ProductManagement.Domain.Entities;

public class Currency : BaseEntity
{
    public string Code { get; private set; } = string.Empty;
    public string NameEn { get; private set; } = string.Empty;
    public string NameAr { get; private set; } = string.Empty;
    public string Symbol { get; private set; } = string.Empty;
    public int DecimalPlaces { get; private set; }
    public decimal ExchangeRate { get; private set; }
    public bool IsDefault { get; private set; }
    public bool IsActive { get; private set; } = true;

    private Currency()
    {
    }

    public Currency(string code, string nameEn, string nameAr, string symbol, int decimalPlaces, decimal exchangeRate, bool isDefault, bool isActive)
    {
        SetDetails(code, nameEn, nameAr, symbol, decimalPlaces, exchangeRate, isActive);
        IsDefault = isDefault;
    }

    public void Update(string code, string nameEn, string nameAr, string symbol, int decimalPlaces, decimal exchangeRate, bool isActive)
    {
        SetDetails(code, nameEn, nameAr, symbol, decimalPlaces, exchangeRate, isActive);
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void MarkAsDefault()
    {
        IsDefault = true;
        IsActive = true;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    public void ClearDefault()
    {
        IsDefault = false;
        UpdatedAtUtc = DateTime.UtcNow;
    }

    private void SetDetails(string code, string nameEn, string nameAr, string symbol, int decimalPlaces, decimal exchangeRate, bool isActive)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new DomainException("Currency code is required.");
        }

        if (string.IsNullOrWhiteSpace(nameEn))
        {
            throw new DomainException("Currency English name is required.");
        }

        if (string.IsNullOrWhiteSpace(nameAr))
        {
            throw new DomainException("Currency Arabic name is required.");
        }

        if (string.IsNullOrWhiteSpace(symbol))
        {
            throw new DomainException("Currency symbol is required.");
        }

        if (decimalPlaces is < 0 or > 6)
        {
            throw new DomainException("Currency decimal places must be between 0 and 6.");
        }

        if (exchangeRate <= 0)
        {
            throw new DomainException("Currency exchange rate must be greater than zero.");
        }

        Code = code.Trim().ToUpperInvariant();
        NameEn = nameEn.Trim();
        NameAr = nameAr.Trim();
        Symbol = symbol.Trim();
        DecimalPlaces = decimalPlaces;
        ExchangeRate = exchangeRate;
        IsActive = isActive;
    }
}
