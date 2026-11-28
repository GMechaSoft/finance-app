using Finance.Infrastructure.Extensions;
using Finance.Application.Utilities;
using Finance.Data.EfCore.Utilities;
using Finance.Domain.Utilities;
using Finance.Infrastructure.Settings;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Finance.Infrastructure.Extensions;

namespace Finance.Infrastructure.Extensions
{
	public static class InfrastructureExtension
	{
		/// <summary>
		///
		/// </summary>
		/// <param name="builder"></param>
		/// <param name="outAppSettings"></param>
		/// <returns></returns>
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

		public static IApplicationBuilder WebApiPosBuild(this IApplicationBuilder appBuilder, IServiceProvider serviceProvider, AppSettings appSettings)
		{
			serviceProvider.MigrateEntityFrameworkDataBase(appSettings.DbConnections.First().Value);
			appBuilder.AddPosBuildWebApiCorsPolicies(appSettings);
			return appBuilder;
		}
	}
}
