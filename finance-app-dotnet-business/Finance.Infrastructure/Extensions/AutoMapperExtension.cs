using Clean.Sdk.Application.Mapper;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Finance.Infrastructure.Extensions
{
	/// <summary>
	/// Extension for AutoMapper configurations.
	/// </summary>
	public static class AutoMapperExtension
	{
		/// <summary>
		/// Adds AutoMapper profiles from the specified assembly to the service collection.
		/// </summary>
		/// <param name="services">The service collection.</param>
		/// <param name="assembly">The assembly to scan for AutoMapper profiles.</param>
		/// <returns>The updated service collection.</returns>
		public static IServiceCollection AddAutoMapperProfiles(this IServiceCollection services, Assembly assembly)
		{
			var profileTypes = assembly.GetTypes()
				.Where(t => t.IsClass && t.GetCustomAttributes(typeof(MapperProfileAttribute), false).Length > 0);

			services.AddAutoMapper(cfg =>
			{
				foreach (var profileType in profileTypes)
				{
					cfg.AddProfile(profileType);
				}
			});
			return services;
		}
	}
}
