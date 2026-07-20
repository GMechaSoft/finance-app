using Microsoft.Extensions.DependencyInjection;
//using System.Data;

namespace Finance.Data.Dapper.MSSQL.Extensions
{
	public static class DataDapperMSSQLExtension
	{
		public static IServiceCollection AddDataDapperMSSQLRepositories(this IServiceCollection services, string connectionString)
		{
			//los repositorios ya se registran con reflection
			// services.AddScoped<IUsuarioRepository, UserRepository>()
			// 	.AddScoped(serviceProvider => new Lazy<IUsuarioRepository>(() => serviceProvider.GetRequiredService<IUsuarioRepository>()));
			return services;
		}
	}
}
