using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Data.EfCore.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class CategoriasYConceptos : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "CategoriaId",
                table: "NotasContables",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ConceptoId",
                table: "NotasContables",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Categorias",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UsuarioId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    EsActiva = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categorias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Categorias_Usuarios_UsuarioId",
                        column: x => x.UsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Conceptos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoriaId = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    EsActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Conceptos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Conceptos_Categorias_CategoriaId",
                        column: x => x.CategoriaId,
                        principalTable: "Categorias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_NotasContables_CategoriaId",
                table: "NotasContables",
                column: "CategoriaId");

            migrationBuilder.CreateIndex(
                name: "IX_NotasContables_ConceptoId",
                table: "NotasContables",
                column: "ConceptoId");

            migrationBuilder.CreateIndex(
                name: "IX_Categorias_UsuarioId_Nombre",
                table: "Categorias",
                columns: new[] { "UsuarioId", "Nombre" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Conceptos_CategoriaId_Nombre",
                table: "Conceptos",
                columns: new[] { "CategoriaId", "Nombre" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_NotasContables_Categorias_CategoriaId",
                table: "NotasContables",
                column: "CategoriaId",
                principalTable: "Categorias",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NotasContables_Conceptos_ConceptoId",
                table: "NotasContables",
                column: "ConceptoId",
                principalTable: "Conceptos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_NotasContables_Categorias_CategoriaId",
                table: "NotasContables");

            migrationBuilder.DropForeignKey(
                name: "FK_NotasContables_Conceptos_ConceptoId",
                table: "NotasContables");

            migrationBuilder.DropTable(
                name: "Conceptos");

            migrationBuilder.DropTable(
                name: "Categorias");

            migrationBuilder.DropIndex(
                name: "IX_NotasContables_CategoriaId",
                table: "NotasContables");

            migrationBuilder.DropIndex(
                name: "IX_NotasContables_ConceptoId",
                table: "NotasContables");

            migrationBuilder.DropColumn(
                name: "CategoriaId",
                table: "NotasContables");

            migrationBuilder.DropColumn(
                name: "ConceptoId",
                table: "NotasContables");
        }
    }
}
