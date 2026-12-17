using Finance.Data.EfCore.MMSQL;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Data.EfCore.MSSQL.Extensions
{
	/// <summary>Registration of the EF Core SQL Server provider.</summary>
	public static class EntityFrameworkMSSQLExtension
	{
		/// <summary>Registers <see cref="MSSQLDbContext"/> as <see cref="IMainEfContext"/> (and its <see cref="Lazy{T}"/>) with <paramref name="connectionString"/>.</summary>
		public static IServiceCollection AddEntityFrameworkMSSQLContext(this IServiceCollection services, string connectionString)
		{
			services.AddDbContext<MSSQLDbContext>(options => options.UseSqlServer(connectionString));
			services.AddScoped<IMainEfContext, MSSQLDbContext>()
				.AddScoped(serviceProvider => new Lazy<IMainEfContext>(() => serviceProvider.GetRequiredService<IMainEfContext>()));
			return services;
		}

	}
}
