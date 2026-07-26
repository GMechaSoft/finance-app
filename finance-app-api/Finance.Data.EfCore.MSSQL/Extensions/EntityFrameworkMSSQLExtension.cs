using Finance.Data.EfCore.MMSQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Data.EfCore.MSSQL.Extensions
{
	public static class EntityFrameworkMSSQLExtension
	{
		public static IServiceCollection AddEntityFrameworkMSSQLContext(this IServiceCollection services, string connectionString)
		{
			services.AddDbContext<MSSQLDbContext>(options => options.UseSqlServer(connectionString));
			services.AddScoped<IContextoPrincipalEf, MSSQLDbContext>()
				.AddScoped(serviceProvider => new Lazy<IContextoPrincipalEf>(() => serviceProvider.GetRequiredService<IContextoPrincipalEf>()));
			return services;
		}

	}
}
