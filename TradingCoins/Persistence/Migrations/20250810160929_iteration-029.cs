using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration029 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Label",
                table: "SolTokenExtraData");

            migrationBuilder.AddColumn<string>(
                name: "FavoritesCategory",
                table: "SolTokenExtraData",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FavoritesInterval",
                table: "SolTokenExtraData",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FavoritesCategory",
                table: "SolTokenExtraData");

            migrationBuilder.DropColumn(
                name: "FavoritesInterval",
                table: "SolTokenExtraData");

            migrationBuilder.AddColumn<string>(
                name: "Label",
                table: "SolTokenExtraData",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: true);
        }
    }
}
