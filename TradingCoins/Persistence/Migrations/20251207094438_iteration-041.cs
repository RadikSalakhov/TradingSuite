using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration041 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GeneralHistory",
                columns: table => new
                {
                    RefDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SolPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RallyCoeff = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPNLMinus = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalPNLPlus = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GeneralHistory", x => x.RefDT);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GeneralHistory");
        }
    }
}
