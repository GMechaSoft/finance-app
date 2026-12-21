using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Data.EfCore.PostgreSql.Migrations
{
    /// <summary>Drops the opening balance of the accounts: a balance is the sum of its notes (HU-0027).</summary>
    public partial class DropInitialBalance : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InitialBalance",
                table: "Accounts");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "InitialBalance",
                table: "Accounts",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            // The opening balance is what the notes do not explain (HU-0027).
            migrationBuilder.Sql("""
                UPDATE "Accounts" AS a
                SET "InitialBalance" = a."Balance" - COALESCE((
                    SELECT SUM(CASE n."Type" WHEN 2 THEN n."Amount" ELSE -n."Amount" END)
                    FROM "Notes" AS n
                    WHERE n."AccountId" = a."Id"), 0);
                """);
        }
    }
}
