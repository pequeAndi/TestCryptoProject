using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Blockchain",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    BlockchainType = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Height = table.Column<int>(type: "INTEGER", nullable: false),
                    Hash = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Time = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LatestUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    PreviousHash = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    PreviousUrl = table.Column<string>(type: "TEXT", maxLength: 500, nullable: false),
                    PeerCount = table.Column<int>(type: "INTEGER", nullable: false),
                    UnconfirmedCount = table.Column<int>(type: "INTEGER", nullable: false),
                    HighGasPrice = table.Column<int>(type: "INTEGER", nullable: false),
                    MediumGasPrice = table.Column<int>(type: "INTEGER", nullable: false),
                    LowGasPrice = table.Column<int>(type: "INTEGER", nullable: false),
                    HighPriorityFee = table.Column<int>(type: "INTEGER", nullable: false),
                    MediumPriorityFee = table.Column<int>(type: "INTEGER", nullable: false),
                    LowPriorityFee = table.Column<int>(type: "INTEGER", nullable: false),
                    LastForkHeight = table.Column<int>(type: "INTEGER", nullable: false),
                    LastForkHash = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Blockchain", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Blockchain_BlockchainType",
                table: "Blockchain",
                column: "BlockchainType");

            migrationBuilder.CreateIndex(
                name: "IX_Blockchain_BlockchainType_CreatedAt",
                table: "Blockchain",
                columns: new[] { "BlockchainType", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Blockchain_CreatedAt",
                table: "Blockchain",
                column: "CreatedAt");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Blockchain");
        }
    }
}
