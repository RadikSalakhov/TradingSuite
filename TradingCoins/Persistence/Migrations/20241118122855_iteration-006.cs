using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration006 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SolTransactionHistory",
                columns: table => new
                {
                    Signature = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Slot = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    InputAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    OutputAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    InputDecimalPlaces = table.Column<int>(type: "int", nullable: false),
                    InputPreBalanceRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    InputPostBalanceRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    OutputDecimalPlaces = table.Column<int>(type: "int", nullable: false),
                    OutputPreBalanceRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    OutputPostBalanceRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    SolFeeRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    SolDiffRaw = table.Column<long>(type: "bigint", nullable: false),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolTransactionHistory", x => x.Signature);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SolTransactionHistory");
        }
    }
}
