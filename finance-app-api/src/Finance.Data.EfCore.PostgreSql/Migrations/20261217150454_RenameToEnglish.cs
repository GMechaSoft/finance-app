using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Data.EfCore.PostgreSql.Migrations
{
    /// <summary>
    /// Renames every table, column, constraint and index from Spanish to English. Written by hand: EF cannot tell a
    /// renamed entity from a new one, so it scaffolds dropping the tables and creating them again, which loses the data.
    /// Here everything is renamed in place.
    /// </summary>
    public partial class RenameToEnglish : Migration
    {
        private static readonly (string Old, string New)[] Tables =
        [
            ("Usuarios", "Users"),
            ("Personas", "Persons"),
            ("EntidadesFinancieras", "FinancialInstitutions"),
            ("CuentasContables", "Accounts"),
            ("TarjetasCredito", "CreditCards"),
            ("Categorias", "Categories"),
            ("Conceptos", "Concepts"),
            ("NotasContables", "Notes"),
        ];

        /// <summary>Columns, by the new name of their table.</summary>
        private static readonly (string Table, string Old, string New)[] Columns =
        [
            ("Users", "Nombre", "Name"),
            ("Users", "NombreUsuario", "UserName"),
            ("Users", "Contrasenia", "Password"),
            ("Users", "EsActivo", "IsActive"),
            ("Persons", "UsuarioId", "UserId"),
            ("Persons", "Nombre", "Name"),
            ("Persons", "SegundoNombre", "MiddleName"),
            ("Persons", "PrimerApellido", "FirstSurname"),
            ("Persons", "SegundoApellido", "SecondSurname"),
            ("FinancialInstitutions", "Nombre", "Name"),
            ("FinancialInstitutions", "Tipo", "Type"),
            ("Accounts", "Nombre", "Name"),
            ("Accounts", "Tipo", "Type"),
            ("Accounts", "PersonaId", "PersonId"),
            ("Accounts", "Saldo", "Balance"),
            ("Accounts", "SaldoInicial", "InitialBalance"),
            ("Accounts", "Moneda", "Currency"),
            ("Accounts", "IdEntidadFinanciera", "FinancialInstitutionId"),
            ("Accounts", "FechaCorte", "CutoffDate"),
            ("Accounts", "Observacion", "Remarks"),
            ("CreditCards", "CuentaId", "AccountId"),
            ("CreditCards", "DiaCorte", "ClosingDay"),
            ("CreditCards", "DiaLimitePago", "PaymentDueDay"),
            ("CreditCards", "Cupo", "CreditLimit"),
            ("CreditCards", "TasaComprasEa", "PurchaseRateAnnual"),
            ("CreditCards", "TasaAvancesEa", "AdvanceRateAnnual"),
            ("Categories", "UsuarioId", "UserId"),
            ("Categories", "Nombre", "Name"),
            ("Categories", "EsActiva", "IsActive"),
            ("Concepts", "CategoriaId", "CategoryId"),
            ("Concepts", "Nombre", "Name"),
            ("Concepts", "EsActivo", "IsActive"),
            ("Notes", "Valor", "Amount"),
            ("Notes", "Tipo", "Type"),
            ("Notes", "Comentario", "Comment"),
            ("Notes", "Fecha", "Date"),
            ("Notes", "CuentaId", "AccountId"),
            ("Notes", "CategoriaId", "CategoryId"),
            ("Notes", "ConceptoId", "ConceptId"),
            ("Notes", "TransferenciaId", "TransferId"),
            ("Notes", "CuentaContraparteId", "CounterpartAccountId"),
            ("Notes", "NumeroCuotas", "InstalmentCount"),
            ("Notes", "TasaMensual", "MonthlyRate"),
            ("Notes", "EsAvance", "IsAdvance"),
            ("Notes", "Radicado", "FilingNumber"),
            ("Notes", "InteresesDelCorte", "InterestClosingDate"),
        ];

        /// <summary>Primary keys, foreign keys and checks, by the new name of their table.</summary>
        private static readonly (string Table, string Old, string New)[] Constraints =
        [
            ("Users", "PK_Usuarios", "PK_Users"),
            ("Persons", "PK_Personas", "PK_Persons"),
            ("Persons", "FK_Personas_Usuarios_UsuarioId", "FK_Persons_Users_UserId"),
            ("FinancialInstitutions", "PK_EntidadesFinancieras", "PK_FinancialInstitutions"),
            ("Accounts", "PK_CuentasContables", "PK_Accounts"),
            ("Accounts", "FK_CuentasContables_EntidadesFinancieras_IdEntidadFinanciera", "FK_Accounts_FinancialInstitutions_FinancialInstitutionId"),
            ("Accounts", "FK_CuentasContables_Personas_PersonaId", "FK_Accounts_Persons_PersonId"),
            ("CreditCards", "PK_TarjetasCredito", "PK_CreditCards"),
            ("CreditCards", "FK_TarjetasCredito_CuentasContables_CuentaId", "FK_CreditCards_Accounts_AccountId"),
            ("Categories", "PK_Categorias", "PK_Categories"),
            ("Categories", "FK_Categorias_Usuarios_UsuarioId", "FK_Categories_Users_UserId"),
            ("Concepts", "PK_Conceptos", "PK_Concepts"),
            ("Concepts", "FK_Conceptos_Categorias_CategoriaId", "FK_Concepts_Categories_CategoryId"),
            ("Notes", "PK_NotasContables", "PK_Notes"),
            ("Notes", "FK_NotasContables_Categorias_CategoriaId", "FK_Notes_Categories_CategoryId"),
            ("Notes", "FK_NotasContables_Conceptos_ConceptoId", "FK_Notes_Concepts_ConceptId"),
            ("Notes", "FK_NotasContables_CuentasContables_CuentaContraparteId", "FK_Notes_Accounts_CounterpartAccountId"),
            ("Notes", "FK_NotasContables_CuentasContables_CuentaId", "FK_Notes_Accounts_AccountId"),
            ("Notes", "CK_NotasContables_PlanDeCuotas", "CK_Notes_InstalmentPlan"),
        ];

        /// <summary>Indexes, by the new name of their table.</summary>
        private static readonly (string Table, string Old, string New)[] Indexes =
        [
            ("Users", "IX_Usuarios_Email", "IX_Users_Email"),
            ("Users", "IX_Usuarios_NombreUsuario", "IX_Users_UserName"),
            ("Persons", "IX_Personas_UsuarioId", "IX_Persons_UserId"),
            ("FinancialInstitutions", "IX_EntidadesFinancieras_Nombre", "IX_FinancialInstitutions_Name"),
            ("Accounts", "IX_CuentasContables_IdEntidadFinanciera", "IX_Accounts_FinancialInstitutionId"),
            ("Accounts", "IX_CuentasContables_PersonaId", "IX_Accounts_PersonId"),
            ("Categories", "IX_Categorias_UsuarioId_Nombre", "IX_Categories_UserId_Name"),
            ("Concepts", "IX_Conceptos_CategoriaId_Nombre", "IX_Concepts_CategoryId_Name"),
            ("Notes", "IX_NotasContables_CategoriaId", "IX_Notes_CategoryId"),
            ("Notes", "IX_NotasContables_ConceptoId", "IX_Notes_ConceptId"),
            ("Notes", "IX_NotasContables_CuentaContraparteId", "IX_Notes_CounterpartAccountId"),
            ("Notes", "IX_NotasContables_CuentaId_Fecha", "IX_Notes_AccountId_Date"),
            ("Notes", "IX_NotasContables_CuentaId_InteresesDelCorte", "IX_Notes_AccountId_InterestClosingDate"),
            ("Notes", "IX_NotasContables_TransferenciaId_Tipo", "IX_Notes_TransferId_Type"),
        ];

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var (old, @new) in Tables) migrationBuilder.RenameTable(name: old, newName: @new);
            foreach (var (table, old, @new) in Columns) migrationBuilder.RenameColumn(name: old, table: table, newName: @new);
            foreach (var (table, old, @new) in Constraints) RenameConstraint(migrationBuilder, table, old, @new);
            foreach (var (table, old, @new) in Indexes) migrationBuilder.RenameIndex(name: old, table: table, newName: @new);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var (table, old, @new) in Indexes) migrationBuilder.RenameIndex(name: @new, table: table, newName: old);
            foreach (var (table, old, @new) in Constraints) RenameConstraint(migrationBuilder, table, @new, old);
            foreach (var (table, old, @new) in Columns) migrationBuilder.RenameColumn(name: @new, table: table, newName: old);
            foreach (var (old, @new) in Tables) migrationBuilder.RenameTable(name: @new, newName: old);
        }

        /// <summary>EF has no operation to rename a constraint. The expression of a check follows its columns by itself.</summary>
        private static void RenameConstraint(MigrationBuilder migrationBuilder, string table, string name, string newName)
            => migrationBuilder.Sql($"ALTER TABLE \"{table}\" RENAME CONSTRAINT \"{name}\" TO \"{newName}\";");
    }
}
