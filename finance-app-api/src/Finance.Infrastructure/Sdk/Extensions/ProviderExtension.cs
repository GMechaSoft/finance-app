using Finance.Domain.Sdk.Ports.Providers;
using Finance.Infrastructure.Sdk.Providers;
using Microsoft.Extensions.DependencyInjection;
using Finance.Domain.Sdk.Ports;

namespace Finance.Infrastructure.Sdk.Extensions
{
	/// <summary>
	/// Registers the infrastructure implementations of the domain provider ports.
	/// </summary>
	public static class ProviderExtension
	{
		/// <summary>
		/// Adds <see cref="ILoggerService"/>, <see cref="IDateTimeProvider"/> and <see cref="IHasherProvider"/> implementations.
		/// </summary>
		/// <param name="services">The service collection.</param>
		/// <returns>The updated service collection.</returns>
		public static IServiceCollection AddProviders(this IServiceCollection services)
		{
			services.AddScoped<ILoggerService, LoggerService>();
			services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
			services.AddSingleton<IHasherProvider, Hasher>();
			return services;
		}
	}
}
