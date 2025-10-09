using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transactions_Hash",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Blocks_BlockchainType_Height",
                table: "Blocks");

            migrationBuilder.DropIndex(
                name: "IX_Blocks_Hash",
                table: "Blocks");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_BlockchainType_Timestamp",
                table: "Transactions",
                columns: new[] { "BlockchainType", "Timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_Hash",
                table: "Transactions",
                column: "Hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TransactionOutputs_TransactionId_Spent",
                table: "TransactionOutputs",
                columns: new[] { "TransactionId", "Spent" });

            migrationBuilder.CreateIndex(
                name: "IX_TransactionInputs_TransactionId_PreviousOutputTxHash_PreviousOutputIndex",
                table: "TransactionInputs",
                columns: new[] { "TransactionId", "PreviousOutputTxHash", "PreviousOutputIndex" });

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
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transactions_BlockchainType_Timestamp",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_Hash",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_TransactionOutputs_TransactionId_Spent",
                table: "TransactionOutputs");

            migrationBuilder.DropIndex(
                name: "IX_TransactionInputs_TransactionId_PreviousOutputTxHash_PreviousOutputIndex",
                table: "TransactionInputs");

            migrationBuilder.DropIndex(
                name: "IX_Blocks_BlockchainType_Height",
                table: "Blocks");

            migrationBuilder.DropIndex(
                name: "IX_Blocks_BlockchainType_Timestamp",
                table: "Blocks");

            migrationBuilder.DropIndex(
                name: "IX_Blocks_Hash",
                table: "Blocks");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_Hash",
                table: "Transactions",
                column: "Hash");

            migrationBuilder.CreateIndex(
                name: "IX_Blocks_BlockchainType_Height",
                table: "Blocks",
                columns: new[] { "BlockchainType", "Height" });

            migrationBuilder.CreateIndex(
                name: "IX_Blocks_Hash",
                table: "Blocks",
                column: "Hash");
        }
    }
}
