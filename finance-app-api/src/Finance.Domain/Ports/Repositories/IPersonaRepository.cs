using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <summary>Persistence port of persons; reads are filtered by owner through <see cref="IRepositorioPorUsuario{T}"/>.</summary>
	public interface IPersonaRepository : IRepository<Persona>, IRepositorioPorUsuario<Persona>
	{
	}
}
