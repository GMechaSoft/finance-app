using Clean.Sdk.Domain.Ports;
using Finance.Domain.Models;

namespace Finance.Domain.Ports.Repositories
{
	public interface INotaContableRepository : IRepository<NotaContable>
	{
		Task<List<NotaContable>> ObtenerPorCuentaIdAsync(int id);
	}
}
