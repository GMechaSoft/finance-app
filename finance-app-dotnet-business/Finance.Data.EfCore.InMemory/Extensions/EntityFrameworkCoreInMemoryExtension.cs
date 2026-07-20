using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Data.EfCore.InMemory.Extensions
{
	public static class EntityFrameworkCoreInMemoryExtension
	{
		public static IServiceCollection AddEntityFrameworkCoreInMemoryContext(this IServiceCollection services, string inMemoryDbName)
		{
			services.AddDbContext<InMemoryContext>(options => options.UseInMemoryDatabase(inMemoryDbName));
			services.AddScoped<IContextoPrincipalEf, InMemoryContext>()
				.AddScoped(serviceProvider => new Lazy<IContextoPrincipalEf>(() => serviceProvider.GetRequiredService<IContextoPrincipalEf>()));
			return services;
		}
	}
}
