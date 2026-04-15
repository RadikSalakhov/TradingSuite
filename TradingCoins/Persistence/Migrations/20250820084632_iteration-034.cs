using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration034 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FavoritesCategory",
                table: "SolTokenExtraData");

            migrationBuilder.DropColumn(
                name: "FavoritesInterval",
                table: "SolTokenExtraData");

            migrationBuilder.AddColumn<bool>(
                name: "FavoritesTradingCoins",
                table: "SolTokenExtraData",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FavoritesTradingCoins",
                table: "SolTokenExtraData");

            migrationBuilder.AddColumn<string>(
                name: "FavoritesCategory",
                table: "SolTokenExtraData",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FavoritesInterval",
                table: "SolTokenExtraData",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: true);
        }
    }
}
