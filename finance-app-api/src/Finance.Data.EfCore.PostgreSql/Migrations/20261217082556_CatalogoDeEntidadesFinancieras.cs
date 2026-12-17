using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Finance.Data.EfCore.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class CatalogoDeEntidadesFinancieras : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EntidadesFinancieras",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    Tipo = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntidadesFinancieras", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "EntidadesFinancieras",
                columns: new[] { "Id", "Nombre", "Tipo" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000001"), "Otra entidad", (short)4 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000001"), "Bancolombia", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000002"), "Banco de Bogotá", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000003"), "Davivienda", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000004"), "BBVA Colombia", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000005"), "Banco de Occidente", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000006"), "Banco Popular", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000007"), "Banco AV Villas", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000008"), "Banco Caja Social", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000009"), "Scotiabank Colpatria", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000010"), "Banco Agrario", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000011"), "Itaú", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000012"), "Banco Falabella", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000013"), "Banco GNB Sudameris", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000014"), "Bancoomeva", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000015"), "Lulo Bank", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000016"), "Nu", (short)1 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000017"), "Nequi", (short)2 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000018"), "DaviPlata", (short)2 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000019"), "dale!", (short)2 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000020"), "Movii", (short)2 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000021"), "PayPal", (short)2 },
                    { new Guid("f1a0c000-0000-4000-8000-000000000022"), "Efectivo", (short)3 }
                });

            // The column was a free Guid until now: accounts that point to nothing become "Otra entidad",
            // otherwise the foreign key below could not be created.
            migrationBuilder.Sql("""
                UPDATE "CuentasContables" AS c
                SET "IdEntidadFinanciera" = '00000000-0000-0000-0000-000000000001'
                WHERE NOT EXISTS (SELECT 1 FROM "EntidadesFinancieras" AS e WHERE e."Id" = c."IdEntidadFinanciera");
                """);

            migrationBuilder.CreateIndex(
                name: "IX_CuentasContables_IdEntidadFinanciera",
                table: "CuentasContables",
                column: "IdEntidadFinanciera");

            migrationBuilder.CreateIndex(
                name: "IX_EntidadesFinancieras_Nombre",
                table: "EntidadesFinancieras",
                column: "Nombre",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CuentasContables_EntidadesFinancieras_IdEntidadFinanciera",
                table: "CuentasContables",
                column: "IdEntidadFinanciera",
                principalTable: "EntidadesFinancieras",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CuentasContables_EntidadesFinancieras_IdEntidadFinanciera",
                table: "CuentasContables");

            migrationBuilder.DropTable(
                name: "EntidadesFinancieras");

            migrationBuilder.DropIndex(
                name: "IX_CuentasContables_IdEntidadFinanciera",
                table: "CuentasContables");
        }
    }
}
