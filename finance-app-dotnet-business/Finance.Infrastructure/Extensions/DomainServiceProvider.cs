using Clean.Sdk.Domain.Services;
using Finance.Domain.Utilities;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure.Extensions
{
	public static class DomainServiceProvider
	{
		public static IServiceCollection AddDomainServices(this IServiceCollection services)
		{

			var tipos = ExtractorEnsamblados.ObtenerEnsambladosPorProyectoYAtributo(nameof(Domain), typeof(ServiceAttribute));
			foreach (var tipo in tipos)
			{
				services.AddScoped(tipo);
				services.EnableLazyLoading();
			}
			return services;
		}
	}
}


