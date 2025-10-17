using Clean.Sdk.Application.Mapper;
using Gbso.Finanzas.Domain.Utilidades;
using Microsoft.Extensions.DependencyInjection;

namespace Gbso.Finanzas.Infrastructure.Extensiones
{
	public static class AutoMapperProvider
	{
		public static IServiceCollection AddAutoMapperProfiles(this IServiceCollection services)
		{
			var perfilesAutoMapper = ExtractorEnsamblados.ObtenerEnsambladosPorProyectoYAtributo(nameof(Domain), typeof(MapperProfileAttribute));
			services.AddAutoMapper(perfilesAutoMapper.ToArray());
			return services;
		}
	}
}
