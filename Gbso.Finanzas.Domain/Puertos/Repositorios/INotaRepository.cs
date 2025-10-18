using Clean.Sdk.Domain.Ports;
using Gbso.Finanzas.Domain.Modelo;

namespace Gbso.Finanzas.Domain.Port.Repositoy
{
	public interface INotaRepository : IRepository<NotaContable>
	{
		Task<List<NotaContable>> ObtenerPorCuentaIdAzync(int id);
	}
}
