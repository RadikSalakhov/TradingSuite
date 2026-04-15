using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration014 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SolTokenPriceRange",
                columns: table => new
                {
                    Address = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CurrentPrice = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    PriceRange_15M_Min = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    PriceRange_15M_Max = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    PriceRange_1H_Min = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    PriceRange_1H_Max = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    PriceRange_4H_Min = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    PriceRange_4H_Max = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    PriceRange_1D_Min = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    PriceRange_1D_Max = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    PriceRange_7D_Min = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    PriceRange_7D_Max = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolTokenPriceRange", x => x.Address);
                    table.ForeignKey(
                        name: "FK_SolTokenPriceRange_SolToken_Address",
                        column: x => x.Address,
                        principalTable: "SolToken",
                        principalColumn: "Address",
                        onDelete: ReferentialAction.Restrict);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SolTokenPriceRange");
        }
    }
}
