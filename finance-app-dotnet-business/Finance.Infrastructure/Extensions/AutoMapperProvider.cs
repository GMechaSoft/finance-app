using Clean.Sdk.Application.Mapper;
using Finance.Domain.Utilities;
using Microsoft.Extensions.DependencyInjection;

namespace Finance.Infrastructure.Extensions
{
	public static class AutoMapperProvider
	{
		public static IServiceCollection AddAutoMapperProfiles(this IServiceCollection services)
		{
			var perfilesAutoMapper = ExtractorEnsamblados.ObtenerEnsambladosPorProyectoYAtributo(nameof(Domain), typeof(MapperProfileAttribute));

			services.AddAutoMapper(cfg => {
				foreach (var profileType in perfilesAutoMapper)
				{
					cfg.AddProfile(profileType);
				}
			});
			return services;
		}
	}
}
