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

		/// <summary>Tells whether at least one note uses the category.</summary>
		Task<bool> ExistenPorCategoriaIdAsync(Guid categoriaId, CancellationToken cancellationToken = default);

		/// <summary>Tells whether at least one note uses the concept.</summary>
		Task<bool> ExistenPorConceptoIdAsync(Guid conceptoId, CancellationToken cancellationToken = default);

		/// <summary>Gets the other note of a transfer, or <see langword="null"/> if it is missing.</summary>
		/// <param name="transferenciaId">The transfer (<see cref="NotaContable.TransferenciaId"/>).</param>
		/// <param name="notaId">The note already at hand.</param>
		/// <param name="cancellationToken">Cancellation token.</param>
		Task<NotaContable?> ObtenerContraparteAsync(Guid transferenciaId, Guid notaId, CancellationToken cancellationToken = default);

		/// <summary>Sum of <see cref="NotaContable.ValorConSigno"/> of every stored note of an account; 0 if it has none.</summary>
		Task<decimal> SumarMovimientosAsync(Guid cuentaId, CancellationToken cancellationToken = default);
	}
}
