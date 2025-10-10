using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BHS.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixForeignKeyConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Blocks_Blocks_PreviousBlockHash",
                table: "Blocks");

            migrationBuilder.DropUniqueConstraint(
                name: "AK_Blocks_Hash",
                table: "Blocks");

            migrationBuilder.AddColumn<Guid>(
                name: "PreviousBlockId",
                table: "Blocks",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Blocks_PreviousBlockId",
                table: "Blocks",
                column: "PreviousBlockId");

            migrationBuilder.AddForeignKey(
                name: "FK_Blocks_Blocks_PreviousBlockId",
                table: "Blocks",
                column: "PreviousBlockId",
                principalTable: "Blocks",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Blocks_Blocks_PreviousBlockId",
                table: "Blocks");

            migrationBuilder.DropIndex(
                name: "IX_Blocks_PreviousBlockId",
                table: "Blocks");

            migrationBuilder.DropColumn(
                name: "PreviousBlockId",
                table: "Blocks");

            migrationBuilder.AddUniqueConstraint(
                name: "AK_Blocks_Hash",
                table: "Blocks",
                column: "Hash");

            migrationBuilder.AddForeignKey(
                name: "FK_Blocks_Blocks_PreviousBlockHash",
                table: "Blocks",
                column: "PreviousBlockHash",
                principalTable: "Blocks",
                principalColumn: "Hash",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
