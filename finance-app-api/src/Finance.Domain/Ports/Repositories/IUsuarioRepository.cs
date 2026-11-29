using Finance.Domain.Ports;
using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	public interface IUsuarioRepository : IRepository<Usuario>
	{
		Task<bool> ValidarUsuarioAsync(string nombreUsuario, string hash, CancellationToken cancellationToken = default);
		Task HabilitarAsync(Guid id, CancellationToken cancellationToken = default);
		Task DeshabilitarAsync(Guid id, CancellationToken cancellationToken = default);
		Task<bool> ExisteNombreUsuarioAsync(string nombreUsuario, CancellationToken cancellationToken = default);
		Task<bool> ExisteEmailAsync(string email, CancellationToken cancellationToken = default);
	}
}
