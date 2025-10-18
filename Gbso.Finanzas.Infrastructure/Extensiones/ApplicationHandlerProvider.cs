using Clean.Sdk.Application.Handlers;
using Gbso.Finanzas.Domain.Utilidades;
using Gbso.Finanzas.Infrastructure.Extensiones;
using Microsoft.Extensions.DependencyInjection;

namespace Gbso.Finanzas.Infrastructure.provider
{
	public static class ApplicationHandlerProvider
	{
		public static IServiceCollection AddAplicationHandlers(this IServiceCollection services)
		{
			var tipos = ExtractorEnsamblados.ObtenerEnsambladosPorProyectoYAtributo(nameof(Application), typeof(AplicacionHandlerAttribute));
			foreach (var tipo in tipos)
			{
				services.AddScoped(tipo);
				services.EnableLazyLoading();
			}
			return services;
		}
	}
}


