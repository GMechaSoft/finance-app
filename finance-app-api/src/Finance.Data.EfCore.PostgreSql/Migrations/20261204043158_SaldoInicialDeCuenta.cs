using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Data.EfCore.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class SaldoInicialDeCuenta : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "SaldoInicial",
                table: "CuentasContables",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            // Existing accounts: opening balance = current balance minus the effect of their notes
            // (TipoNota.Credito = 2 adds, Debito subtracts), so recalculating does not change them.
            migrationBuilder.Sql("""
                UPDATE "CuentasContables" AS c
                SET "SaldoInicial" = c."Saldo" - COALESCE((
                    SELECT SUM(CASE WHEN n."Tipo" = 2 THEN n."Valor" ELSE -n."Valor" END)
                    FROM "NotasContables" AS n
                    WHERE n."CuentaId" = c."Id"), 0);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SaldoInicial",
                table: "CuentasContables");
        }
    }
}
