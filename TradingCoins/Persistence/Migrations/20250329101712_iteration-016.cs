using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration016 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_GridPosition_Address_Status",
                table: "GridPosition",
                columns: new[] { "Address", "Status" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_GridPosition_Address_Status",
                table: "GridPosition");
        }
    }
}
