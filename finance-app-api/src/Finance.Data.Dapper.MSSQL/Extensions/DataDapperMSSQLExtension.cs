using Finance.Domain.Ports.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Finance.Data.Dapper.MSSQL.Sdk;

namespace Finance.Data.Dapper.MSSQL.Extensions
{
	/// <summary>
	/// DI registration of the Dapper provider for SQL Server.
	/// </summary>
	public static class DataDapperMSSQLExtension
	{
		/// <summary>
		/// Registers the repositories implemented with Dapper. It must be called after <c>AddRepositories</c>
		/// so these implementations replace the EF Core ones.
		/// </summary>
		public static IServiceCollection AddDataDapperMSSQLRepositories(this IServiceCollection services, string connectionString)
		{
			services.AddSingleton(new SqlConnectionFactory(connectionString));
			services.AddScoped<IUsuarioRepository, UsuarioRepository>();
			return services;
		}
	}
}
