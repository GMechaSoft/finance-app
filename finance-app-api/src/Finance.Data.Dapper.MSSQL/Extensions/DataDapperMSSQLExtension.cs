using Finance.Domain.Ports.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Finance.Data.Dapper.MSSQL.Sdk;

namespace Finance.Data.Dapper.MSSQL.Extensions
{
	/// <summary>
	/// Registro en DI del proveedor Dapper para SQL Server.
	/// </summary>
	public static class DataDapperMSSQLExtension
	{
		/// <summary>
		/// Registra los repositorios implementados con Dapper. Debe llamarse después de <c>AddRepositories</c>
		/// para que estas implementaciones reemplacen a las de EF Core.
		/// </summary>
		public static IServiceCollection AddDataDapperMSSQLRepositories(this IServiceCollection services, string connectionString)
		{
			services.AddSingleton(new SqlConnectionFactory(connectionString));
			services.AddScoped<IUsuarioRepository, UsuarioRepository>();
			return services;
		}
	}
}
