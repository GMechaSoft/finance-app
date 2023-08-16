using Gbso.Finance.Cl.DalService;
using Gbso.Finance.Dal.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Gbso.Finance.Dal
{
	public static class DataAccesProvider
	{

		public static IServiceCollection AddDbContext(IServiceCollection services, string connectionString) => services.AddDbContext<RootContext>(options => options.UseNpgsql(connectionString));
		
		public static IServiceCollection AddDataAcces(this IServiceCollection services)
		{
			return services
				.AddScoped<IPeopleDal, PeopleDal>()
				.AddScoped(serviceProvider => new Lazy<IPeopleDal>(() => serviceProvider.GetRequiredService<IPeopleDal>()))
				.AddScoped<IAcountDal, AcountDal>()
				.AddScoped(seriveProvider => new Lazy<IAcountDal>(() => seriveProvider.GetRequiredService<IAcountDal>()))
				.AddScoped<INoteDal, NoteDal>()
				.AddScoped(seriveProvider => new Lazy<INoteDal>(() => seriveProvider.GetRequiredService<INoteDal>()));
		}
	}
}
