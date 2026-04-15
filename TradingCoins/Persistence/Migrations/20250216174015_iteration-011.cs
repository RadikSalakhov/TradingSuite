using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration011 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SolTransactionHistory_Status",
                table: "SolTransactionHistory");

            migrationBuilder.CreateIndex(
                name: "IX_SolTransactionHistory_Status_CreateDT",
                table: "SolTransactionHistory",
                columns: new[] { "Status", "CreateDT" })
                .Annotation("SqlServer:Include", new[] { "InputAddress", "OutputAddress", "SolDiffRaw" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_SolTransactionHistory_Status_CreateDT",
                table: "SolTransactionHistory");

            migrationBuilder.CreateIndex(
                name: "IX_SolTransactionHistory_Status",
                table: "SolTransactionHistory",
                column: "Status")
                .Annotation("SqlServer:Include", new[] { "InputAddress", "OutputAddress", "SolDiffRaw" });
        }
    }
}
