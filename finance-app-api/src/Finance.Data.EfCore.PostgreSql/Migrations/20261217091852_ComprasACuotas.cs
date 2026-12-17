using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Data.EfCore.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class ComprasACuotas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "EsAvance",
                table: "NotasContables",
                type: "boolean",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroCuotas",
                table: "NotasContables",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Radicado",
                table: "NotasContables",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TasaMensual",
                table: "NotasContables",
                type: "numeric(9,6)",
                precision: 9,
                scale: 6,
                nullable: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_NotasContables_PlanDeCuotas",
                table: "NotasContables",
                sql: "(\"NumeroCuotas\" IS NULL AND \"TasaMensual\" IS NULL AND \"EsAvance\" IS NULL AND \"Radicado\" IS NULL) OR (\"NumeroCuotas\" IS NOT NULL AND \"TasaMensual\" IS NOT NULL AND \"EsAvance\" IS NOT NULL)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropCheckConstraint(
                name: "CK_NotasContables_PlanDeCuotas",
                table: "NotasContables");

            migrationBuilder.DropColumn(
                name: "EsAvance",
                table: "NotasContables");

            migrationBuilder.DropColumn(
                name: "NumeroCuotas",
                table: "NotasContables");

            migrationBuilder.DropColumn(
                name: "Radicado",
                table: "NotasContables");

            migrationBuilder.DropColumn(
                name: "TasaMensual",
                table: "NotasContables");
        }
    }
}
