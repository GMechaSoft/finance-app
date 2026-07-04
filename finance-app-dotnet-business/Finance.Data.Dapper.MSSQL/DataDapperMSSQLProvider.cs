using Finance.Domain.Ports.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Data.Dapper.MSSQL
{
	public static class DataDapperMSSQLProvider
	{
		public static IServiceCollection AddDataEfCoreRepositories(this IServiceCollection services)
		{
			services.AddScoped<IUsuarioRepository, UserRepository>()
				.AddScoped(serviceProvider => new Lazy<IUsuarioRepository>(() => serviceProvider.GetRequiredService<IUsuarioRepository>()));
			return services;
		}
	}
}
