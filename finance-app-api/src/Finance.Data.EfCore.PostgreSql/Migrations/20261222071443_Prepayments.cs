using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Data.EfCore.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class Prepayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PrepaidNoteId",
                table: "Notes",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<short>(
                name: "PrepaymentEffect",
                table: "Notes",
                type: "smallint",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Notes_PrepaidNoteId",
                table: "Notes",
                column: "PrepaidNoteId");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Notes_Prepayment",
                table: "Notes",
                sql: "\"PrepaidNoteId\" IS NULL OR \"PrepaymentEffect\" IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Notes_Notes_PrepaidNoteId",
                table: "Notes",
                column: "PrepaidNoteId",
                principalTable: "Notes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Notes_Notes_PrepaidNoteId",
                table: "Notes");

            migrationBuilder.DropIndex(
                name: "IX_Notes_PrepaidNoteId",
                table: "Notes");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Notes_Prepayment",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "PrepaidNoteId",
                table: "Notes");

            migrationBuilder.DropColumn(
                name: "PrepaymentEffect",
                table: "Notes");
        }
    }
}
