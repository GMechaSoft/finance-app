using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Data.EfCore.PostgreSql.Extensions
{
	/// <summary>
	/// Registration of the PostgreSQL provider.
	/// </summary>
	public static class EntityFrameworkPostgreSqlExtension
	{
		/// <summary>
		/// Registra <see cref="PostgreSqlDbContext"/> como <see cref="IMainEfContext"/>.
		/// </summary>
		/// <param name="services">The service collection.</param>
		/// <param name="connectionString">Npgsql connection string.</param>
		/// <returns>The same service collection.</returns>
		public static IServiceCollection AddEntityFrameworkPostgreSqlContext(this IServiceCollection services, string connectionString)
		{
			services.AddDbContext<PostgreSqlDbContext>(options => options.UseNpgsql(connectionString));
			services.AddScoped<IMainEfContext, PostgreSqlDbContext>()
				.AddScoped(serviceProvider => new Lazy<IMainEfContext>(() => serviceProvider.GetRequiredService<IMainEfContext>()));
			return services;
		}
	}
}
