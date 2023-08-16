using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Gbso.Finanzas.Data.EfCore.MMSQL
{
	public static class DataEfMssqlProvider
	{
		public static IServiceCollection AgregarContextoEfCoreMssql(this IServiceCollection services, string connectionString)
		{
			services.AddDbContext<MSSQLDbContext>(options => options.UseSqlServer(connectionString));
			services.AddScoped<IContextoPrincipalEf, MSSQLDbContext>()
				.AddScoped(serviceProvider => new Lazy<IContextoPrincipalEf>(() => serviceProvider.GetRequiredService<IContextoPrincipalEf>()));
			return services;
		}
	}
}
