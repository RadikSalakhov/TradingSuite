using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration023 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsLiquidityCompliant",
                table: "SolTokenSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsLiquidityCompliant",
                table: "SolTokenSettings");
        }
    }
}
