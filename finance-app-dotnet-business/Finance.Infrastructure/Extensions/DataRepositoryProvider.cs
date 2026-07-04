using Clean.Sdk.Domain.Ports;
using Finance.Domain.Utilities;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure.Extensions
{
	public static class DataRepositoryProvider
	{
		public static IServiceCollection AddRepositories(this IServiceCollection services)
		{
			var tipos = ExtractorEnsamblados.ObtenerEnsambladosPorProyectoYAtributo(nameof(Data.EfCore), typeof(RepositoryAttribute));
			foreach (var tipo in tipos)
			{
				var @interface = tipo.GetInterfaces().Single();
				services.AddScoped(@interface, tipo);
				services.EnableLazyLoading();
			}
			return services;
		}
	}
}
