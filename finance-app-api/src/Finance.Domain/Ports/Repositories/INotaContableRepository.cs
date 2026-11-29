using Finance.Domain.Ports;
using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	public interface INotaContableRepository : IRepository<NotaContable>
	{
		Task<List<NotaContable>> ObtenerPorCuentaIdAsync(Guid cuentaId, CancellationToken cancellationToken = default);
	}
}
