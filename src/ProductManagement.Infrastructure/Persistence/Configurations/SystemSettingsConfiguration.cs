using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Infrastructure.Persistence.Configurations;

public class SystemSettingsConfiguration : IEntityTypeConfiguration<SystemSettings>
{
    public void Configure(EntityTypeBuilder<SystemSettings> builder)
    {
        builder.ToTable("SystemSettings");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SiteNameEn).HasMaxLength(120).IsRequired();
        builder.Property(x => x.SiteNameAr).HasMaxLength(120).IsRequired();
        builder.Property(x => x.LogoUrl).HasMaxLength(500);
        builder.Property(x => x.HeaderTextEn).HasMaxLength(250);
        builder.Property(x => x.HeaderTextAr).HasMaxLength(250);
        builder.Property(x => x.PrimaryTextColor).HasMaxLength(7).IsRequired();
        builder.Property(x => x.ButtonColor).HasMaxLength(7).IsRequired();
        builder.Property(x => x.BackgroundColor).HasMaxLength(7).IsRequired();
        builder.Property(x => x.AccentColor).HasMaxLength(7).IsRequired();
        builder.Property(x => x.StoreBackgroundColor).HasMaxLength(7).IsRequired();
        builder.Property(x => x.FontFamily).HasMaxLength(80).IsRequired();
        builder.Property(x => x.ConcurrencyStamp).HasMaxLength(32).IsRequired().IsConcurrencyToken();
        builder.HasOne(x => x.Currency)
            .WithMany()
            .HasForeignKey(x => x.CurrencyId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
