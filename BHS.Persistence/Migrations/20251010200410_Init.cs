using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Blocks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    BlockchainType = table.Column<int>(type: "INTEGER", nullable: false),
                    Hash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    Height = table.Column<int>(type: "INTEGER", nullable: false),
                    PreviousBlockHash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false),
                    MerkleRoot = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    Nonce = table.Column<long>(type: "INTEGER", nullable: false),
                    TransactionCount = table.Column<int>(type: "INTEGER", nullable: false),
                    Size = table.Column<long>(type: "INTEGER", nullable: false),
                    Version = table.Column<long>(type: "INTEGER", nullable: false),
                    Bits = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    TotalFees = table.Column<decimal>(type: "TEXT", precision: 18, scale: 8, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blocks", x => x.Id);
                    table.UniqueConstraint("AK_Blocks_Hash", x => x.Hash);
                    table.ForeignKey(
                        name: "FK_Blocks_Blocks_PreviousBlockHash",
                        column: x => x.PreviousBlockHash,
                        principalTable: "Blocks",
                        principalColumn: "Hash",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    BlockchainType = table.Column<int>(type: "INTEGER", nullable: false),
                    Hash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    BlockId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Timestamp = table.Column<DateTime>(type: "TEXT", nullable: false),
                    TotalInput = table.Column<decimal>(type: "TEXT", precision: 18, scale: 8, nullable: false),
                    TotalOutput = table.Column<decimal>(type: "TEXT", precision: 18, scale: 8, nullable: false),
                    Fee = table.Column<decimal>(type: "TEXT", precision: 18, scale: 8, nullable: false),
                    InputCount = table.Column<int>(type: "INTEGER", nullable: false),
                    OutputCount = table.Column<int>(type: "INTEGER", nullable: false),
                    Size = table.Column<long>(type: "INTEGER", nullable: false),
                    Version = table.Column<long>(type: "INTEGER", nullable: false),
                    LockTime = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Confirmed = table.Column<bool>(type: "INTEGER", nullable: false),
                    Confirmations = table.Column<int>(type: "INTEGER", nullable: false),
                    Confidence = table.Column<decimal>(type: "TEXT", precision: 5, scale: 4, nullable: false),
                    ReceiveCount = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ChangeAddress = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    BlockIndex = table.Column<int>(type: "INTEGER", nullable: false),
                    OptInRbf = table.Column<bool>(type: "INTEGER", nullable: false),
                    DoubleOf = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    DataProtocol = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Hex = table.Column<string>(type: "TEXT", maxLength: 10000, nullable: false),
                    NextInputs = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    NextOutputs = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transactions_Blocks_BlockId",
                        column: x => x.BlockId,
                        principalTable: "Blocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransactionInputs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    TransactionId = table.Column<Guid>(type: "TEXT", nullable: false),
                    PreviousOutputTxHash = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    PreviousOutputIndex = table.Column<int>(type: "INTEGER", nullable: false),
                    ScriptSig = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    ScriptSigAsm = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: false),
                    Witness = table.Column<string>(type: "TEXT", nullable: false),
                    Sequence = table.Column<long>(type: "INTEGER", nullable: false),
                    Addresses = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                    ScriptType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Value = table.Column<decimal>(type: "TEXT", precision: 18, scale: 8, nullable: false),
                    Age = table.Column<int>(type: "INTEGER", nullable: false),
                    WalletName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    WalletToken = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionInputs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionInputs_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransactionOutputs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    TransactionId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Index = table.Column<int>(type: "INTEGER", nullable: false),
                    Value = table.Column<decimal>(type: "TEXT", precision: 18, scale: 8, nullable: false),
                    ScriptPubKey = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: false),
                    ScriptPubKeyAsm = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: false),
                    ScriptPubKeyType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Addresses = table.Column<string>(type: "TEXT", nullable: false),
                    SpentBy = table.Column<string>(type: "TEXT", maxLength: 64, nullable: false),
                    Spent = table.Column<bool>(type: "INTEGER", nullable: false),
                    SpentHeight = table.Column<int>(type: "INTEGER", nullable: false),
                    SpentTime = table.Column<DateTime>(type: "TEXT", nullable: true),
                    DataHex = table.Column<string>(type: "TEXT", maxLength: 10000, nullable: false),
                    DataString = table.Column<string>(type: "TEXT", maxLength: 5000, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionOutputs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransactionOutputs_Transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "Transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Blocks_BlockchainType",
                table: "Blocks",
                column: "BlockchainType");

            migrationBuilder.CreateIndex(
                name: "IX_Blocks_BlockchainType_Hash",
                table: "Blocks",
                columns: new[] { "BlockchainType", "Hash" });

            migrationBuilder.CreateIndex(
                name: "IX_Blocks_BlockchainType_Height",
                table: "Blocks",
                columns: new[] { "BlockchainType", "Height" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Blocks_BlockchainType_Timestamp",
                table: "Blocks",
                columns: new[] { "BlockchainType", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_Blocks_Hash",
                table: "Blocks",
                column: "Hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Blocks_Height",
                table: "Blocks",
                column: "Height");

            migrationBuilder.CreateIndex(
                name: "IX_Blocks_PreviousBlockHash",
                table: "Blocks",
                column: "PreviousBlockHash");

            migrationBuilder.CreateIndex(
                name: "IX_Blocks_Timestamp",
                table: "Blocks",
                column: "Timestamp");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionInputs_PreviousOutputTxHash",
                table: "TransactionInputs",
                column: "PreviousOutputTxHash");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionInputs_TransactionId",
                table: "TransactionInputs",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionInputs_TransactionId_PreviousOutputTxHash_PreviousOutputIndex",
                table: "TransactionInputs",
                columns: new[] { "TransactionId", "PreviousOutputTxHash", "PreviousOutputIndex" });

            migrationBuilder.CreateIndex(
                name: "IX_TransactionOutputs_SpentBy",
                table: "TransactionOutputs",
                column: "SpentBy");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionOutputs_TransactionId",
                table: "TransactionOutputs",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionOutputs_TransactionId_Index",
                table: "TransactionOutputs",
                columns: new[] { "TransactionId", "Index" });

            migrationBuilder.CreateIndex(
                name: "IX_TransactionOutputs_TransactionId_Spent",
                table: "TransactionOutputs",
                columns: new[] { "TransactionId", "Spent" });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BlockchainType",
                table: "Transactions",
                column: "BlockchainType");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BlockchainType_Hash",
                table: "Transactions",
                columns: new[] { "BlockchainType", "Hash" });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BlockchainType_Timestamp",
                table: "Transactions",
                columns: new[] { "BlockchainType", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BlockId",
                table: "Transactions",
                column: "BlockId");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BlockId_Timestamp",
                table: "Transactions",
                columns: new[] { "BlockId", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_Hash",
                table: "Transactions",
                column: "Hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_Timestamp",
                table: "Transactions",
                column: "Timestamp");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransactionInputs");

            migrationBuilder.DropTable(
                name: "TransactionOutputs");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "Blocks");
        }
    }
}
