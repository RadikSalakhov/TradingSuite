using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration007 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SolTransactionHistory_CreateDT",
                table: "SolTransactionHistory",
                column: "CreateDT");

            migrationBuilder.CreateIndex(
                name: "IX_SolTransactionHistory_Status",
                table: "SolTransactionHistory",
                column: "Status")
                .Annotation("SqlServer:Include", new[] { "InputAddress", "OutputAddress", "SolDiffRaw" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SolTransactionHistory_CreateDT",
                table: "SolTransactionHistory");

            migrationBuilder.DropIndex(
                name: "IX_SolTransactionHistory_Status",
                table: "SolTransactionHistory");
        }
    }
}
