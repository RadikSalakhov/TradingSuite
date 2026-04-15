using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration022 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PumpMode",
                table: "SolTokenSettings");

            migrationBuilder.AddColumn<bool>(
                name: "IsPumpCandidate",
                table: "SolTokenSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPumpCandidate",
                table: "SolTokenSettings");

            migrationBuilder.AddColumn<int>(
                name: "PumpMode",
                table: "SolTokenSettings",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
