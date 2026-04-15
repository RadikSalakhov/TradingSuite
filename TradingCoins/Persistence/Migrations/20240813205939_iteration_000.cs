using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TradingCoins.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class iteration_000 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CoinGeckoPool",
                columns: table => new
                {
                    BaseAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    QuoteAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    PoolAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    DexId = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    PoolCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RetriesAmount = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoinGeckoPool", x => new { x.BaseAddress, x.QuoteAddress });
                });

            migrationBuilder.CreateTable(
                name: "DexScreenerPair",
                columns: table => new
                {
                    BaseAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    QuoteAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    PairAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    DexId = table.Column<string>(type: "nvarchar(16)", maxLength: 16, nullable: false),
                    PairCreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RetriesAmount = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DexScreenerPair", x => new { x.BaseAddress, x.QuoteAddress });
                });

            migrationBuilder.CreateTable(
                name: "SettingsItem",
                columns: table => new
                {
                    TypeName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PropertyName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    BoolValue = table.Column<bool>(type: "bit", nullable: false),
                    IntValue = table.Column<int>(type: "int", nullable: false),
                    DecimalValue = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    DateTimeValue = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StringValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettingsItem", x => new { x.TypeName, x.PropertyName });
                });

            migrationBuilder.CreateTable(
                name: "SolTokenExclusion",
                columns: table => new
                {
                    Address = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolTokenExclusion", x => x.Address);
                });

            migrationBuilder.CreateTable(
                name: "SolTransaction",
                columns: table => new
                {
                    Signature = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    InputAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    OutputAddress = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    SolTransactionStatus = table.Column<int>(type: "int", nullable: false),
                    SolTransactionError = table.Column<string>(type: "nvarchar(1024)", maxLength: 1024, nullable: false),
                    LastValidBlockHeight = table.Column<decimal>(type: "decimal(20,0)", nullable: false),
                    LastSendTransactionDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InputDecimalPlaces = table.Column<int>(type: "int", nullable: false),
                    InputPreBalanceRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    InputPostBalanceRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    OutputDecimalPlaces = table.Column<int>(type: "int", nullable: false),
                    OutputPreBalanceRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    OutputPostBalanceRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    SolFeeRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    SolDiffRaw = table.Column<long>(type: "bigint", nullable: false),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolTransaction", x => x.Signature);
                });

            migrationBuilder.CreateTable(
                name: "SolToken",
                columns: table => new
                {
                    Address = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    QuantityRaw = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    DecimalPlaces = table.Column<int>(type: "int", nullable: false),
                    IsInitialized = table.Column<bool>(type: "bit", nullable: false),
                    Supply = table.Column<decimal>(type: "decimal(38,0)", nullable: false),
                    FreezeAuthority = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    MintAuthority = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    AveragePriceDecimal = table.Column<decimal>(type: "decimal(38,19)", nullable: false),
                    LastSolTransactionSignature = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: true),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolToken", x => x.Address);
                    table.ForeignKey(
                        name: "FK_SolToken_SolTransaction_LastSolTransactionSignature",
                        column: x => x.LastSolTransactionSignature,
                        principalTable: "SolTransaction",
                        principalColumn: "Signature",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SolTransactionData",
                columns: table => new
                {
                    Signature = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                    Bytes = table.Column<byte[]>(type: "varbinary(max)", nullable: false),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolTransactionData", x => x.Signature);
                    table.ForeignKey(
                        name: "FK_SolTransactionData_SolTransaction_Signature",
                        column: x => x.Signature,
                        principalTable: "SolTransaction",
                        principalColumn: "Signature",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SolTokenSettings",
                columns: table => new
                {
                    Address = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    TradingBotEnabled = table.Column<bool>(type: "bit", nullable: false),
                    IsInFavorites = table.Column<bool>(type: "bit", nullable: false),
                    IsObsolete = table.Column<bool>(type: "bit", nullable: false),
                    CreateDT = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateDT = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolTokenSettings", x => x.Address);
                    table.ForeignKey(
                        name: "FK_SolTokenSettings_SolToken_Address",
                        column: x => x.Address,
                        principalTable: "SolToken",
                        principalColumn: "Address",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SolToken_LastSolTransactionSignature",
                table: "SolToken",
                column: "LastSolTransactionSignature",
                unique: true,
                filter: "[LastSolTransactionSignature] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SolTransaction_SolTransactionStatus",
                table: "SolTransaction",
                column: "SolTransactionStatus")
                .Annotation("SqlServer:Include", new[] { "InputAddress", "OutputAddress", "SolDiffRaw", "UpdateDT" });

            migrationBuilder.CreateIndex(
                name: "IX_SolTransaction_SolTransactionStatus_UpdateDT",
                table: "SolTransaction",
                columns: new[] { "SolTransactionStatus", "UpdateDT" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CoinGeckoPool");

            migrationBuilder.DropTable(
                name: "DexScreenerPair");

            migrationBuilder.DropTable(
                name: "SettingsItem");

            migrationBuilder.DropTable(
                name: "SolTokenExclusion");

            migrationBuilder.DropTable(
                name: "SolTokenSettings");

            migrationBuilder.DropTable(
                name: "SolTransactionData");

            migrationBuilder.DropTable(
                name: "SolToken");

            migrationBuilder.DropTable(
                name: "SolTransaction");
        }
    }
}
