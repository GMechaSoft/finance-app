using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Data.EfCore.Extensions
{
	/// <summary>Migration helpers for the main EF Core context.</summary>
	public static class EntityFrameworkMSSQLExtension
	{
		/// <summary>
		/// Migrates the database for the specified context type.
		/// </summary>
		/// <param name="service">The service provider.</param>
		/// <returns>The service provider.</returns>
		public static IServiceProvider MigrateMainEntityFrameworkContext(this IServiceProvider service)
		{
			using (var serviceScope = service.CreateScope())
			{
				var dbContext = serviceScope.ServiceProvider.GetRequiredService<IContextoPrincipalEf>();
				dbContext.Database.Migrate();
			}
			return service;
		}
	}
}