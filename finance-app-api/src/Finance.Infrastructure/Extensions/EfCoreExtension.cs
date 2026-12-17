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
			DbType dbType = RequiredSetting.Get(dbConnection.DbType, $"{nameof(AppSettings.DbConnections)}:<name>:{nameof(DbConnection.DbType)}");
			string connectionString = RequiredSetting.Get(dbConnection.ConnectionString, $"{nameof(AppSettings.DbConnections)}:<name>:{nameof(DbConnection.ConnectionString)}");

			switch (dbType)
			{
				case DbType.MSSQL:
					services.AddEntityFrameworkMSSQLContext(connectionString);
					break;
				case DbType.InMemory:
					services.AddEntityFrameworkCoreInMemoryContext(connectionString);
					break;
				case DbType.Dapper:
					// Dapper only implements IUsuarioRepository. The other repositories and the migrations use the EF context of SQL Server.
					services.AddEntityFrameworkMSSQLContext(connectionString);
					services.AddDataDapperMSSQLRepositories(connectionString);
					break;
				case DbType.PostgreSql:
					services.AddEntityFrameworkPostgreSqlContext(connectionString);
					break;
				default:
					throw new ConfigurationException($"{nameof(DbConnection.DbType)} '{dbType}' is not supported.");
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
					case DbType.InMemory:
						// No migrations: without this the catalogs seeded by the model would be empty.
						service.EnsureMainEntityFrameworkContextCreated();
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
