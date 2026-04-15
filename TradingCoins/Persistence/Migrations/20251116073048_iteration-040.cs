using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration040 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CircSupply",
                table: "SolTokenExtraData");

            migrationBuilder.DropColumn(
                name: "FDV",
                table: "SolTokenExtraData");

            migrationBuilder.DropColumn(
                name: "HighSingleOwnership",
                table: "SolTokenExtraData");

            migrationBuilder.DropColumn(
                name: "HoldersAmount",
                table: "SolTokenExtraData");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "SolTokenExtraData");

            migrationBuilder.DropColumn(
                name: "Liquidity",
                table: "SolTokenExtraData");

            migrationBuilder.DropColumn(
                name: "OrganicScore",
                table: "SolTokenExtraData");

            migrationBuilder.DropColumn(
                name: "TopHoldersCoeff",
                table: "SolTokenExtraData");

            migrationBuilder.RenameColumn(
                name: "TotalSupply",
                table: "SolTokenExtraData",
                newName: "BurnCoeff");

            migrationBuilder.AddColumn<string>(
                name: "PoolId",
                table: "SolTokenExtraData",
                type: "nvarchar(64)",
                maxLength: 64,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PoolId",
                table: "SolTokenExtraData");

            migrationBuilder.RenameColumn(
                name: "BurnCoeff",
                table: "SolTokenExtraData",
                newName: "TotalSupply");

            migrationBuilder.AddColumn<decimal>(
                name: "CircSupply",
                table: "SolTokenExtraData",
                type: "decimal(38,19)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "FDV",
                table: "SolTokenExtraData",
                type: "decimal(38,19)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "HighSingleOwnership",
                table: "SolTokenExtraData",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "HoldersAmount",
                table: "SolTokenExtraData",
                type: "decimal(38,19)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "SolTokenExtraData",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "Liquidity",
                table: "SolTokenExtraData",
                type: "decimal(38,19)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "OrganicScore",
                table: "SolTokenExtraData",
                type: "decimal(38,19)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TopHoldersCoeff",
                table: "SolTokenExtraData",
                type: "decimal(38,19)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}
