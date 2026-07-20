using Clean.Sdk.Domain.Exceptions;
using Clean.Sdk.Infrastructure.Exceptions;
using Finance.Data.Dapper.MSSQL.Extensions;
using Finance.Data.EfCore.Extensions;
using Finance.Data.EfCore.InMemory.Extensions;
using Finance.Data.EfCore.MSSQL.Extensions;
using Finance.Infrastructure.Settings;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure.Extensions
{
	/// <summary>
	/// Provider for Entity Framework Core configurations and operations.
	/// </summary>
	public static class EfCoreExtension
	{
		/// <summary>
		/// Adds Entity Framework Core context to the service collection.
		/// </summary>
		/// <param name="services">The service collection.</param>
		/// <param name="dbConecction">The database connection configuration.</param>
		/// <returns>The service collection.</returns>
		public static IServiceCollection AddEntityFrameworkContext(this IServiceCollection services, DbConnection dbConecction)
		{
			switch (dbConecction.DbType)
			{
				case DbType.MSSQL:
					services.AddEntityFrameworkMSSQLContext(dbConecction.ConnectionString);
					break;
				case DbType.InMemory:
					services.AddEntityFrameworkCoreInMemoryContext(dbConecction.ConnectionString);
					break;
				case DbType.Dapper:
					services.AddDataDapperMSSQLRepositories(dbConecction.ConnectionString);
					break;
				case DbType.PostgreSql:
				// services.AddEntityFrameworkPostgreSqlContext(dbConecction.ConnectionString);
				// services.AddDbContext<TImplementarion>(options => options.UseNpgsql(dbConecction.ConnectionString));
				// break;
				default:
					throw new ConfigurationException("Error en configuración de base de datos");
			}

			// return services.AddScoped<TContext, TImplementarion>();
			return services;
		}

		/// <summary>
		/// Migrates the database for the specified context type.
		/// </summary>
		/// <param name="service">The service provider.</param>
		/// <param name="dbConnection">The database connection configuration.</param>
		/// <returns>The service provider.</returns>
		/// <exception cref="AppExeption">Thrown when an error occurs during migration.</exception>
		public static IServiceProvider MigrateEntityFrameworkDataBase(this IServiceProvider service, DbConnection dbConnection)
		{
			try
			{
				switch (dbConnection.DbType)
				{
					case DbType.MSSQL:
					case DbType.Dapper:
					case DbType.PostgreSql:
						service.MigrateMainEntityFrameworkContext();
						break;
					default:
						break;
				}
			}
			catch (Exception)
			{
				throw new ConfigurationException("Error durante la migración de la base de datos");
			}
			return service;
		}
	}
}
