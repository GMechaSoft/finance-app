using Clean.Sdk.Domain.Ports;
using Finance.Domain.Models;

namespace Finance.Domain.Ports.Repositories
{
	public interface INotaRepository : IRepository<NotaContable>
	{
		Task<List<NotaContable>> ObtenerPorCuentaIdAsync(int id);
	}
}
