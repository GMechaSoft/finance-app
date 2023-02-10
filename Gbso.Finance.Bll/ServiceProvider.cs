using Gbso.Finance.Bll.Contracts;
using Gbso.Finance.Dal;
using Microsoft.Extensions.DependencyInjection;
using System.Net.NetworkInformation;

namespace Gbso.Finance.Bll
{
	public static class ServiceProvider
	{
		public static IServiceCollection AddDbContext(this IServiceCollection services, string connectionString) => DataAccesProvider.AddDbContext(services, connectionString);

		public static IServiceCollection AddDataAcces(this IServiceCollection services) => DataAccesProvider.AddDataAcces(services);
		
		public static IServiceCollection AddServices(this IServiceCollection services)
		{
			return services
				.AddScoped<IPeopleService, PeopleService>()
				.AddScoped(serviceProvider => new Lazy<IPeopleService>(() => serviceProvider.GetRequiredService<IPeopleService>()))
				.AddScoped<IAcountService, AcountService>()
				.AddScoped(serviceProvider => new Lazy<IAcountService>(() => serviceProvider.GetRequiredService<IAcountService>()))
				.AddScoped<INoteService, NoteService>()
				.AddScoped(serviceProvider => new Lazy<INoteService>(() => serviceProvider.GetRequiredService<INoteService>()));
		}
	}
}
