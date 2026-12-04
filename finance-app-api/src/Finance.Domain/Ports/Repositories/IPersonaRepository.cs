using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	public interface IPersonaRepository : IRepository<Persona>, IRepositorioPorUsuario<Persona>
	{
	}
}
