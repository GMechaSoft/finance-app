using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Finance.Data.EfCore.PostgreSql
{
	/// <summary>
	/// Crea el contexto para <c>dotnet ef</c> (migraciones). Generar una migración no necesita
	/// una base de datos; aplicarla con <c>dotnet ef database update</c> sí.
	/// </summary>
	public sealed class PostgreSqlDbContextFactory : IDesignTimeDbContextFactory<PostgreSqlDbContext>
	{
		/// <summary>Variable de entorno con la cadena de conexión para las herramientas de EF.</summary>
		public const string CONNECTION_STRING_ENVIRONMENT_VARIABLE = "FINANCE_POSTGRESQL_MIGRATIONS";

		/// <summary>Cadena por defecto: la base de datos de desarrollo de docker-compose.</summary>
		public const string DEFAULT_CONNECTION_STRING = "Host=localhost;Port=5432;Database=Finance;Username=postgres;Password=postgres";

		/// <inheritdoc />
		public PostgreSqlDbContext CreateDbContext(string[] args)
		{
			string connectionString = Environment.GetEnvironmentVariable(CONNECTION_STRING_ENVIRONMENT_VARIABLE) ?? DEFAULT_CONNECTION_STRING;
			var optionsBuilder = new DbContextOptionsBuilder<PostgreSqlDbContext>();
			optionsBuilder.UseNpgsql(connectionString);
			return new PostgreSqlDbContext(optionsBuilder.Options);
		}
	}
}
