using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration015 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GridPosition",
                columns: table => new
                {
                    Address = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    RefDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TokensAmountRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    TokenDecimalPlaces = table.Column<int>(type: "int", nullable: false),
                    BuySolDiffRaw = table.Column<long>(type: "bigint", nullable: false),
                    SellSolDiffRaw = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    BuyTransactionSignature = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    SellTransactionSignature = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GridPosition", x => new { x.Address, x.RefDT });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GridPosition");
        }
    }
}
