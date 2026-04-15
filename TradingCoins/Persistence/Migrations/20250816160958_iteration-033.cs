using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration033 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "FavoritesInterval",
                table: "SolTokenExtraData",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1024)",
                oldMaxLength: 1024);

            migrationBuilder.AlterColumn<string>(
                name: "FavoritesCategory",
                table: "SolTokenExtraData",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(1024)",
                oldMaxLength: 1024);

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

            migrationBuilder.AddColumn<decimal>(
                name: "TotalSupply",
                table: "SolTokenExtraData",
                type: "decimal(38,19)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.DropColumn(
                name: "TotalSupply",
                table: "SolTokenExtraData");

            migrationBuilder.AlterColumn<string>(
                name: "FavoritesInterval",
                table: "SolTokenExtraData",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(1024)",
                oldMaxLength: 1024,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FavoritesCategory",
                table: "SolTokenExtraData",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(1024)",
                oldMaxLength: 1024,
                oldNullable: true);
        }
    }
}
