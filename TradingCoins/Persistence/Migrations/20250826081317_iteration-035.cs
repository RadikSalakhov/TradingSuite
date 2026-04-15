using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration035 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AutoSetCompleted",
                table: "SolTokenSettings");

            migrationBuilder.DropColumn(
                name: "FavoritesCoinGecko",
                table: "SolTokenExtraData");

            migrationBuilder.DropColumn(
                name: "FavoritesTradingCoins",
                table: "SolTokenExtraData");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AutoSetCompleted",
                table: "SolTokenSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FavoritesCoinGecko",
                table: "SolTokenExtraData",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "FavoritesTradingCoins",
                table: "SolTokenExtraData",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
