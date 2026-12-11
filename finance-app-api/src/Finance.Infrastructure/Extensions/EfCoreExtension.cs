using Finance.Domain.Sdk.Exceptions;
using Finance.Infrastructure.Sdk.Exceptions;
using Finance.Data.Dapper.MSSQL.Extensions;
using Finance.Data.EfCore.Extensions;
using Finance.Data.EfCore.InMemory.Extensions;
using Finance.Data.EfCore.MSSQL.Extensions;
using Finance.Data.EfCore.PostgreSql.Extensions;
using Finance.Infrastructure.Sdk.Settings;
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
		/// <param name="dbConnection">The database connection configuration.</param>
		/// <returns>The service collection.</returns>
		/// <exception cref="ConfigurationException">The connection has no supported <see cref="DbConnection.DbType"/> or no connection string.</exception>
		public static IServiceCollection AddEntityFrameworkContext(this IServiceCollection services, DbConnection dbConnection)
		{
			switch (dbConnection.DbType)
			{
				case DbType.MSSQL:
					services.AddEntityFrameworkMSSQLContext(dbConnection.ConnectionString);
					break;
				case DbType.InMemory:
					services.AddEntityFrameworkCoreInMemoryContext(dbConnection.ConnectionString);
					break;
				case DbType.Dapper:
					// Dapper solo implementa IUsuarioRepository. Los demás repositorios y las migraciones usan el contexto EF de SQL Server.
					services.AddEntityFrameworkMSSQLContext(dbConnection.ConnectionString);
					services.AddDataDapperMSSQLRepositories(dbConnection.ConnectionString);
					break;
				case DbType.PostgreSql:
					services.AddEntityFrameworkPostgreSqlContext(dbConnection.ConnectionString);
					break;
				default:
					throw new ConfigurationException("Error en configuración de base de datos");
			}

			return services;
		}

		/// <summary>
		/// Migrates the database for the specified context type.
		/// </summary>
		/// <param name="service">The service provider.</param>
		/// <param name="dbConnection">The database connection configuration.</param>
		/// <returns>The service provider.</returns>
		/// <exception cref="AppException">Thrown when an error occurs during migration.</exception>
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
