using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductManagement.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class _20261229160955_AddSettingsAndCurrencies : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Currencies",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                NameEn = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                NameAr = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                Symbol = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                DecimalPlaces = table.Column<int>(type: "int", nullable: false),
                ExchangeRate = table.Column<decimal>(type: "decimal(18,6)", precision: 18, scale: 6, nullable: false),
                IsDefault = table.Column<bool>(type: "bit", nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Currencies", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "SystemSettings",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                SiteNameEn = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                SiteNameAr = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                LogoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                HeaderTextEn = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                HeaderTextAr = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                PrimaryTextColor = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                ButtonColor = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                BackgroundColor = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                AccentColor = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                StoreBackgroundColor = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: false),
                FontFamily = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                CurrencyId = table.Column<int>(type: "int", nullable: false),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(32)", maxLength: 32, nullable: false),
                CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SystemSettings", x => x.Id);
                table.ForeignKey(
                    name: "FK_SystemSettings_Currencies_CurrencyId",
                    column: x => x.CurrencyId,
                    principalTable: "Currencies",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Currencies_Code",
            table: "Currencies",
            column: "Code",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Currencies_IsDefault",
            table: "Currencies",
            column: "IsDefault");

        migrationBuilder.CreateIndex(
            name: "IX_SystemSettings_CurrencyId",
            table: "SystemSettings",
            column: "CurrencyId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "SystemSettings");

        migrationBuilder.DropTable(
            name: "Currencies");
    }
}
