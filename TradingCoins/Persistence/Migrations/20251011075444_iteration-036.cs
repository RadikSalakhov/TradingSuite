using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration036 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_SolToken_SuccessfulTransactionSignature",
                table: "SolToken",
                column: "SuccessfulTransactionSignature",
                unique: true,
                filter: "[SuccessfulTransactionSignature] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_SolToken_SolTransaction_SuccessfulTransactionSignature",
                table: "SolToken",
                column: "SuccessfulTransactionSignature",
                principalTable: "SolTransaction",
                principalColumn: "Signature",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SolToken_SolTransaction_SuccessfulTransactionSignature",
                table: "SolToken");

            migrationBuilder.DropIndex(
                name: "IX_SolToken_SuccessfulTransactionSignature",
                table: "SolToken");
        }
    }
}
