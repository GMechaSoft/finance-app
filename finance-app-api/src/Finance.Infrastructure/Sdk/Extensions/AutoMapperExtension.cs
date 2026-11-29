using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Finance.Infrastructure.Sdk.Extensions
{
	/// <summary>
	/// Extension for AutoMapper configurations.
	/// </summary>
	public static class AutoMapperExtension
	{
		/// <summary>
		/// Registers every AutoMapper <see cref="AutoMapper.Profile"/> found in the specified assembly.
		/// </summary>
		/// <param name="services">The service collection.</param>
		/// <param name="assembly">The assembly to scan for AutoMapper profiles.</param>
		/// <returns>The updated service collection.</returns>
		public static IServiceCollection AddAutoMapperProfiles(this IServiceCollection services, Assembly assembly)
		{
			services.AddAutoMapper(cfg => cfg.AddMaps(assembly));
			return services;
		}
	}
}
