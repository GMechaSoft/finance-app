using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Data.EfCore.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class AutenticacionPropiedadYFechaDeNota : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NotasContables_CuentaId",
                table: "NotasContables");

            migrationBuilder.AlterColumn<string>(
                name: "Contrasenia",
                table: "Usuarios",
                type: "character varying(128)",
                unicode: false,
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character(64)",
                oldUnicode: false,
                oldFixedLength: true,
                oldMaxLength: 64);

            migrationBuilder.AddColumn<Guid>(
                name: "UsuarioId",
                table: "Personas",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<DateOnly>(
                name: "Fecha",
                table: "NotasContables",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.CreateIndex(
                name: "IX_Personas_UsuarioId",
                table: "Personas",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_NotasContables_CuentaId_Fecha",
                table: "NotasContables",
                columns: new[] { "CuentaId", "Fecha" });

            migrationBuilder.AddForeignKey(
                name: "FK_Personas_Usuarios_UsuarioId",
                table: "Personas",
                column: "UsuarioId",
                principalTable: "Usuarios",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Personas_Usuarios_UsuarioId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_Personas_UsuarioId",
                table: "Personas");

            migrationBuilder.DropIndex(
                name: "IX_NotasContables_CuentaId_Fecha",
                table: "NotasContables");

            migrationBuilder.DropColumn(
                name: "UsuarioId",
                table: "Personas");

            migrationBuilder.DropColumn(
                name: "Fecha",
                table: "NotasContables");

            migrationBuilder.AlterColumn<string>(
                name: "Contrasenia",
                table: "Usuarios",
                type: "character(64)",
                unicode: false,
                fixedLength: true,
                maxLength: 64,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(128)",
                oldUnicode: false,
                oldMaxLength: 128);

            migrationBuilder.CreateIndex(
                name: "IX_NotasContables_CuentaId",
                table: "NotasContables",
                column: "CuentaId");
        }
    }
}
