using Gbso.Finanzas.Application.Mappers;
using Gbso.Finanzas.Domain.Utilidades;
using Microsoft.Extensions.DependencyInjection;

namespace Gbso.Finanzas.Infrastructure.Extensiones
{
	public static class AutoMapperProvider
	{
		public static IServiceCollection AddAutoMapperProfiles(this IServiceCollection services)
		{
			var perfilesAutoMapper = ExtractorEnsamblados.ObtenerEnsambladosPorProyectoYAtributo(nameof(Domain), typeof(AutoMapperprofileAttribute));
			services.AddAutoMapper(perfilesAutoMapper.ToArray());
			return services;
		}
	}
}
