using Finance.Domain.Models;
using Finance.Domain.Sdk.Ports;

namespace Finance.Domain.Ports.Repositories
{
	/// <remarks>A note belongs to the user that owns its account. Lists come newest first (date, then id).</remarks>
	public interface INotaContableRepository : IRepository<NotaContable>, IRepositorioPorUsuario<NotaContable>
	{
		/// <summary>Gets the notes of an account.</summary>
		Task<NotaContable[]> ObtenerPorCuentaIdAsync(Guid cuentaId, CancellationToken cancellationToken = default);

		/// <summary>Tells whether the account has at least one note.</summary>
		Task<bool> ExistenPorCuentaIdAsync(Guid cuentaId, CancellationToken cancellationToken = default);
	}
}
