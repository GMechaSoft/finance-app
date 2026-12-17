using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.PostgreSql
{
	/// <summary>
	/// Main context on PostgreSQL. The whole model is in <see cref="ContextoPrincialEf{TContext}"/>;
	/// only what is specific to PostgreSQL goes here. Its migrations live in this project.
	/// </summary>
	public sealed class PostgreSqlDbContext : ContextoPrincialEf<PostgreSqlDbContext>
	{
		/// <summary>
		/// Creates the context with the Npgsql options.
		/// </summary>
		/// <param name="options">Options of the context.</param>
		public PostgreSqlDbContext(DbContextOptions<PostgreSqlDbContext> options) : base(options)
		{
		}

		/// <inheritdoc />
		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);
		}
	}
}
