using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateEntitiesWithTransactionsInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BlockIndex",
                table: "Transactions",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "DataProtocol",
                table: "Transactions",
                type: "TEXT",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DoubleOf",
                table: "Transactions",
                type: "TEXT",
                maxLength: 64,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Hex",
                table: "Transactions",
                type: "TEXT",
                maxLength: 10000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NextInputs",
                table: "Transactions",
                type: "TEXT",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NextOutputs",
                table: "Transactions",
                type: "TEXT",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "OptInRbf",
                table: "Transactions",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "DataHex",
                table: "TransactionOutputs",
                type: "TEXT",
                maxLength: 10000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DataString",
                table: "TransactionOutputs",
                type: "TEXT",
                maxLength: 5000,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WalletName",
                table: "TransactionInputs",
                type: "TEXT",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WalletToken",
                table: "TransactionInputs",
                type: "TEXT",
                maxLength: 200,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BlockIndex",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "DataProtocol",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "DoubleOf",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "Hex",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "NextInputs",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "NextOutputs",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "OptInRbf",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "DataHex",
                table: "TransactionOutputs");

            migrationBuilder.DropColumn(
                name: "DataString",
                table: "TransactionOutputs");

            migrationBuilder.DropColumn(
                name: "WalletName",
                table: "TransactionInputs");

            migrationBuilder.DropColumn(
                name: "WalletToken",
                table: "TransactionInputs");
        }
    }
}
