using Clean.Sdk.Domain.Ports;
using Finance.Domain.Models;

namespace Finance.Domain.Ports.Repositories
{
	public interface IUsuarioRepository : IRepository<Usuario>
	{
		Task<bool> ValidateUserAsync(string nombreUsuario, string hash, CancellationToken cancellationToken = default);
		Task HabilitarAsync(int id, CancellationToken cancellationToken = default);
		Task DeshabilitarAsync(int id, CancellationToken cancellationToken = default);
	}
}
