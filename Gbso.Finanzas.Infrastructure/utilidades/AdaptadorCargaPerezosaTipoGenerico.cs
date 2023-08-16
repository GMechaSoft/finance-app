using Microsoft.Extensions.DependencyInjection;

namespace Gbso.Finanzas.Infrastructure.provider
{
	/// <summary>
	/// Esta clase sirve como adaptador para habilitar la carga perezosa de los servicios por tipo generico
	/// </summary>
	internal class AdaptadorCargaPerezosaTipoGenerico<T> : Lazy<T> where T : class
	{
		public AdaptadorCargaPerezosaTipoGenerico(IServiceScopeFactory scopeFactory)
			: base(() =>
			{
				var scope = scopeFactory.CreateScope();
				return scope.ServiceProvider.GetRequiredService<T>();
			})
		{
		}
	}
}
