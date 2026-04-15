using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration008 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "BlockTime",
                table: "SolTransactionHistory",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BlockTime",
                table: "SolTransactionHistory");
        }
    }
}
