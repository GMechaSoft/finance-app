using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Data.EfCore.PostgreSql.Migrations
{
    /// <inheritdoc />
    public partial class OpcionalesComoNull : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "SegundoNombre",
                table: "Personas",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "SegundoApellido",
                table: "Personas",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Observacion",
                table: "CuentasContables",
                type: "character varying(250)",
                maxLength: 250,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250);

            // "No value" used to be stored as an empty string; from now on it is NULL.
            migrationBuilder.Sql(@"UPDATE ""Personas"" SET ""SegundoNombre"" = NULL WHERE btrim(""SegundoNombre"") = '';");
            migrationBuilder.Sql(@"UPDATE ""Personas"" SET ""SegundoApellido"" = NULL WHERE btrim(""SegundoApellido"") = '';");
            migrationBuilder.Sql(@"UPDATE ""CuentasContables"" SET ""Observacion"" = NULL WHERE btrim(""Observacion"") = '';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The old columns are NOT NULL: bring back the empty string before restoring the constraint.
            migrationBuilder.Sql(@"UPDATE ""Personas"" SET ""SegundoNombre"" = '' WHERE ""SegundoNombre"" IS NULL;");
            migrationBuilder.Sql(@"UPDATE ""Personas"" SET ""SegundoApellido"" = '' WHERE ""SegundoApellido"" IS NULL;");
            migrationBuilder.Sql(@"UPDATE ""CuentasContables"" SET ""Observacion"" = '' WHERE ""Observacion"" IS NULL;");

            migrationBuilder.AlterColumn<string>(
                name: "SegundoNombre",
                table: "Personas",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SegundoApellido",
                table: "Personas",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(50)",
                oldMaxLength: 50,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Observacion",
                table: "CuentasContables",
                type: "character varying(250)",
                maxLength: 250,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250,
                oldNullable: true);
        }
    }
}
