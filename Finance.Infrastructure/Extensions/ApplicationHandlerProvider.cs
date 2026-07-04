using Clean.Sdk.Application.Handlers;
using Finance.Domain.Utilities;
using Finance.Infrastructure.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure.Extensions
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


