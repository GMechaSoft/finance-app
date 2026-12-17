using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="Concepto"/>. Every method works only on those of <c>usuarioId</c>: one of another user is
	/// reported as missing.
	/// </summary>
	public interface IConceptoService
	{
		/// <summary>Stores a new concept.</summary>
		/// <exception cref="NotFoundException">The category does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">There is already one with that name, ignoring case.</exception>
		Task<Concepto> RegistrarAsync(Guid usuarioId, Concepto concepto, CancellationToken cancellationToken = default);

		/// <summary>Gets every concept of the user, or only those of one of its categories, active or not, ordered by name.</summary>
		/// <exception cref="NotFoundException">A category is given and it does not exist or belongs to another user.</exception>
		Task<Concepto[]> ListarAsync(Guid usuarioId, Guid? categoriaId = null, CancellationToken cancellationToken = default);

		/// <summary>Renames a concept. The notes that use it show the new name.</summary>
		/// <exception cref="NotFoundException">The concept does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">There is already another one with that name, ignoring case.</exception>
		Task<Concepto> ActualizarAsync(Guid usuarioId, Guid id, string? nombre, CancellationToken cancellationToken = default);

		/// <summary>Activates or deactivates a concept. An inactive one cannot be chosen, but the notes that use it keep it.</summary>
		/// <exception cref="NotFoundException">The concept does not exist or belongs to another user.</exception>
		Task<Concepto> CambiarEstadoAsync(Guid usuarioId, Guid id, bool activar, CancellationToken cancellationToken = default);

		/// <summary>Deletes a concept without notes.</summary>
		/// <exception cref="NotFoundException">The concept does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">It has notes: it can only be deactivated.</exception>
		Task EliminarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default);
	}
}
