using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration026 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataSource",
                table: "SolTokenSettings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DataSource",
                table: "SolTokenSettings",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
