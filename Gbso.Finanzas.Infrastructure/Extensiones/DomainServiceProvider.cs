using Clean.Sdk.Domain.Services;
using Gbso.Finanzas.Domain.Utilidades;
using Microsoft.Extensions.DependencyInjection;

namespace Gbso.Finanzas.Infrastructure.Extensiones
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


