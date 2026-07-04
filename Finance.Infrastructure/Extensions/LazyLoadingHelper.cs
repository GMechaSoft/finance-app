using Finance.Infrastructure.Utilities;
using Finance.Infrastructure.Extensions;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure.Extensions
{
	internal static class LazyLoadingHelper
	{
		/// <summary>
		/// Habilita la carga perezosa para el último servicio inyectado
		/// </summary>
		public static IServiceCollection EnableLazyLoading(this IServiceCollection services)
		{
			var ultimoServicio = services.Last();
			var tipoPeresoso = typeof(Lazy<>).MakeGenericType(ultimoServicio.ServiceType);
			var implementacionTipoPeresoso = typeof(AdaptadorCargaPerezosaTipoGenerico<>).MakeGenericType(ultimoServicio.ServiceType);
			services.Add(new ServiceDescriptor(tipoPeresoso, implementacionTipoPeresoso, ultimoServicio.Lifetime));
			return services;
		}
	}
}
