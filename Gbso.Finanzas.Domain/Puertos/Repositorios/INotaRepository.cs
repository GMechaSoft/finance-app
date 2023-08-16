using Clean.Sdk.Domain.Ports;
using Gbso.Finanzas.Domain.Entity;

namespace Gbso.Finanzas.Domain.Port.Repositoy
{
	public interface INotaRepository : IRepository<Nota>
	{
		Task<List<Nota>> ObtenerPorCuentaIdAzync(int id);
	}
}
