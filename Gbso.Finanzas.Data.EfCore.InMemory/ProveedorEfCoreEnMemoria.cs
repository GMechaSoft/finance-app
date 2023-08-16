using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Gbso.Finanzas.Data.EfCore.InMemory
{
	public static class ProveedorEfCoreEnMemoria
	{
		public static IServiceCollection AgregarContextoEfCoreEnMemoria(this IServiceCollection services, string inMemoryDbName)
		{
			services.AddDbContext<ContextoEnMemoria>(options => options.UseInMemoryDatabase(inMemoryDbName));
			services.AddScoped<IContextoPrincipalEf, ContextoEnMemoria>()
				.AddScoped(serviceProvider => new Lazy<IContextoPrincipalEf>(() => serviceProvider.GetRequiredService<IContextoPrincipalEf>()));
			return services;
		}
	}
}
