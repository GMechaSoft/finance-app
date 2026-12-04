using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <remarks>An account belongs to the user that owns its person.</remarks>
	public interface ICuentaContableRepository : IRepository<CuentaContable>, IRepositorioPorUsuario<CuentaContable>
	{
		/// <summary>Gets the accounts of a person.</summary>
		Task<CuentaContable[]> ObtenerPorPersonaIdAsync(Guid personaId, CancellationToken cancellationToken = default);

		/// <summary>Tells whether the person has at least one account.</summary>
		Task<bool> ExistenPorPersonaIdAsync(Guid personaId, CancellationToken cancellationToken = default);
	}
}
