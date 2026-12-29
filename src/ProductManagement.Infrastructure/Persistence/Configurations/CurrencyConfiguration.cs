using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Infrastructure.Persistence.Configurations;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.ToTable("Currencies");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Code).HasMaxLength(3).IsRequired();
        builder.Property(x => x.NameEn).HasMaxLength(80).IsRequired();
        builder.Property(x => x.NameAr).HasMaxLength(80).IsRequired();
        builder.Property(x => x.Symbol).HasMaxLength(8).IsRequired();
        builder.Property(x => x.ExchangeRate).HasPrecision(18, 6);
        builder.HasIndex(x => x.Code).IsUnique();
        builder.HasIndex(x => x.IsDefault);
    }
}
