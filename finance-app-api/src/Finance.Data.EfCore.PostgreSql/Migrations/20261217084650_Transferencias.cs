using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Data.EfCore.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class Transferencias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CuentaContraparteId",
                table: "NotasContables",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TransferenciaId",
                table: "NotasContables",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotasContables_CuentaContraparteId",
                table: "NotasContables",
                column: "CuentaContraparteId");

            migrationBuilder.CreateIndex(
                name: "IX_NotasContables_TransferenciaId_Tipo",
                table: "NotasContables",
                columns: new[] { "TransferenciaId", "Tipo" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_NotasContables_CuentasContables_CuentaContraparteId",
                table: "NotasContables",
                column: "CuentaContraparteId",
                principalTable: "CuentasContables",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotasContables_CuentasContables_CuentaContraparteId",
                table: "NotasContables");

            migrationBuilder.DropIndex(
                name: "IX_NotasContables_CuentaContraparteId",
                table: "NotasContables");

            migrationBuilder.DropIndex(
                name: "IX_NotasContables_TransferenciaId_Tipo",
                table: "NotasContables");

            migrationBuilder.DropColumn(
                name: "CuentaContraparteId",
                table: "NotasContables");

            migrationBuilder.DropColumn(
                name: "TransferenciaId",
                table: "NotasContables");
        }
    }
}
