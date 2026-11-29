using Microsoft.EntityFrameworkCore;

namespace Finance.Data.EfCore.PostgreSql
{
	/// <summary>
	/// Contexto principal sobre PostgreSQL. El modelo completo está en <see cref="ContextoPrincialEf{TContext}"/>;
	/// aquí solo va lo que sea propio de PostgreSQL. Sus migraciones viven en este proyecto.
	/// </summary>
	public sealed class PostgreSqlDbContext : ContextoPrincialEf<PostgreSqlDbContext>
	{
		/// <summary>
		/// Crea el contexto con las opciones de Npgsql.
		/// </summary>
		/// <param name="options">Opciones del contexto.</param>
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
