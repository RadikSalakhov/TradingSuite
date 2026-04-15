using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration024 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CoinGeckoPool");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CoinGeckoPool",
                columns: table => new
                {
                    BaseAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    QuoteAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DexId = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    PoolAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    PoolCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RetriesAmount = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoinGeckoPool", x => new { x.BaseAddress, x.QuoteAddress });
                });
        }
    }
}
