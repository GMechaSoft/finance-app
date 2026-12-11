using Finance.Infrastructure.Sdk.Extensions;
using Finance.Application.Utilities;
using Finance.Data.EfCore.Utilities;
using Finance.Domain.Utilities;
using Finance.Infrastructure.Sdk.Middlewares;
using Finance.Infrastructure.Sdk.Settings;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Finance.Infrastructure.Extensions
{
	/// <summary>Composition root: wires every layer into the ASP.NET Core host.</summary>
	public static class InfrastructureExtension
	{
		/// <summary>
		/// Registers settings, JWT authentication, CORS, AutoMapper, MediatR, domain services, repositories,
		/// the persistence provider picked by the main connection's <c>DbType</c>, and the providers.
		/// </summary>
		/// <param name="builder">The host builder.</param>
		/// <param name="outAppSettings">The bound application settings, needed later by <see cref="WebApiPosBuild"/>.</param>
		/// <returns>The same builder.</returns>
		public static IHostApplicationBuilder AddInfrastructureServices(this IHostApplicationBuilder builder, out AppSettings outAppSettings)
		{
			// WebApi settings
			builder
				.AddAppSettingProviders(DomainAssemblyHelper.DomainAssembly, out AppSettings appSettings, true)
				.AddConfigurationSources();

			DbConnection dbConnection = appSettings.GetConnection(appSettings.MainDbConnectionName);
			outAppSettings = appSettings;
			builder.Services
				.AddWebApiAutenticacionToken(appSettings)
				.AddWebApiCorsPolicies(appSettings)
				.AddAutoMapperProfiles(ApplicationAssemblyHelper.ApplicationAssembly)
				.AddMediatR(config => config.RegisterServicesFromAssembly(ApplicationAssemblyHelper.ApplicationAssembly))
				.AddDomainServices(DomainAssemblyHelper.DomainAssembly)
				.AddRepositories(EfCoreAssemblyHelper.EfCoreAssembly)
				// Va después de AddRepositories: con DbType.Dapper reemplaza el IUsuarioRepository de EF Core.
				.AddEntityFrameworkContext(dbConnection)
				.AddProviders()
				.AddLazySupport();
			return builder;
		}

		/// <summary>Configures the built app: the exception middleware first, then the EF migrations of the main connection, then CORS.</summary>
		public static IApplicationBuilder WebApiPosBuild(this IApplicationBuilder appBuilder, IServiceProvider serviceProvider, AppSettings appSettings)
		{
			// Primero en el pipeline, para que capture las excepciones de todo lo que viene después.
			appBuilder.UseMiddleware<ExceptionMiddleware>();
			serviceProvider.MigrateEntityFrameworkDataBase(appSettings.DbConnections.First().Value);
			appBuilder.AddPosBuildWebApiCorsPolicies(appSettings);
			return appBuilder;
		}
	}
}
