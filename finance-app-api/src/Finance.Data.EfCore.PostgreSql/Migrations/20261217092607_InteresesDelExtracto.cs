using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Data.EfCore.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class InteresesDelExtracto : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "InteresesDelCorte",
                table: "NotasContables",
                type: "date",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_NotasContables_CuentaId_InteresesDelCorte",
                table: "NotasContables",
                columns: new[] { "CuentaId", "InteresesDelCorte" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_NotasContables_CuentaId_InteresesDelCorte",
                table: "NotasContables");

            migrationBuilder.DropColumn(
                name: "InteresesDelCorte",
                table: "NotasContables");
        }
    }
}
