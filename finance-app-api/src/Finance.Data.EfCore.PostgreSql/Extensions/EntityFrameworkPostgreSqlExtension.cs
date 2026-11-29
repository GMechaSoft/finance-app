using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Data.EfCore.PostgreSql.Extensions
{
	/// <summary>
	/// Registro del proveedor PostgreSQL.
	/// </summary>
	public static class EntityFrameworkPostgreSqlExtension
	{
		/// <summary>
		/// Registra <see cref="PostgreSqlDbContext"/> como <see cref="IContextoPrincipalEf"/>.
		/// </summary>
		/// <param name="services">La colección de servicios.</param>
		/// <param name="connectionString">Cadena de conexión de Npgsql.</param>
		/// <returns>La misma colección de servicios.</returns>
		public static IServiceCollection AddEntityFrameworkPostgreSqlContext(this IServiceCollection services, string connectionString)
		{
			services.AddDbContext<PostgreSqlDbContext>(options => options.UseNpgsql(connectionString));
			services.AddScoped<IContextoPrincipalEf, PostgreSqlDbContext>()
				.AddScoped(serviceProvider => new Lazy<IContextoPrincipalEf>(() => serviceProvider.GetRequiredService<IContextoPrincipalEf>()));
			return services;
		}
	}
}
