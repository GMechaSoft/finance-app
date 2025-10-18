using Clean.Sdk.Domain.Ports;
using Gbso.Finanzas.Domain.Modelo;

namespace Gbso.Finanzas.Domain.Port.Repositoy
{
	public interface IUsuarioRepository : IRepository<Usuario>
	{
		Task<bool> ValidateUserAsync(string nombreUsuario, string hash, CancellationToken cancellationToken = default);
		Task HabilitarAsync(int id, CancellationToken cancellationToken = default);
		Task DeshabilitarAsync(int id, CancellationToken cancellationToken = default);
	}
}
