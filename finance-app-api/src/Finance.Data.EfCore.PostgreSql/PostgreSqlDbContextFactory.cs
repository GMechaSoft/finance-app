using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Finance.Data.EfCore.PostgreSql
{
	/// <summary>
	/// Creates the context for <c>dotnet ef</c> (migrations). Generating a migration does not need
	/// a database; applying it with <c>dotnet ef database update</c> does.
	/// </summary>
	public sealed class PostgreSqlDbContextFactory : IDesignTimeDbContextFactory<PostgreSqlDbContext>
	{
		/// <summary>Environment variable with the connection string for the EF tools.</summary>
		public const string CONNECTION_STRING_ENVIRONMENT_VARIABLE = "FINANCE_POSTGRESQL_MIGRATIONS";

		/// <summary>Default connection string: the development database of docker-compose.</summary>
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
