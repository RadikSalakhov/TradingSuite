using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration_001 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SolPosition",
                columns: table => new
                {
                    Address = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    RefDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SolRaw = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    QuantityRaw = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolPosition", x => new { x.Address, x.RefDT });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SolPosition");
        }
    }
}
