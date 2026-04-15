using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration005 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "IsInFavorites",
                table: "SolTokenSettings",
                newName: "IsTrending");

            migrationBuilder.AddColumn<bool>(
                name: "IsFavorite",
                table: "SolTokenSettings",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsFavorite",
                table: "SolTokenSettings");

            migrationBuilder.RenameColumn(
                name: "IsTrending",
                table: "SolTokenSettings",
                newName: "IsInFavorites");
        }
    }
}
