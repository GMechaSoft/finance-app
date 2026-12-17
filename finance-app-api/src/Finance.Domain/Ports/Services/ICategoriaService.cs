using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="Categoria"/>. Every method works only on those of <c>usuarioId</c>: one of another user is
	/// reported as missing.
	/// </summary>
	public interface ICategoriaService
	{
		/// <summary>Stores a new category.</summary>
		/// <exception cref="ConflictException">There is already one with that name, ignoring case.</exception>
		Task<Categoria> RegistrarAsync(Categoria categoria, CancellationToken cancellationToken = default);

		/// <summary>Gets every category of the user, active or not, ordered by name.</summary>
		Task<Categoria[]> ListarAsync(Guid usuarioId, CancellationToken cancellationToken = default);

		/// <summary>Renames a category. The notes that use it show the new name.</summary>
		/// <exception cref="NotFoundException">The category does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">There is already another one with that name, ignoring case.</exception>
		Task<Categoria> ActualizarAsync(Guid usuarioId, Guid id, string? nombre, CancellationToken cancellationToken = default);

		/// <summary>Activates or deactivates a category. An inactive one cannot be chosen, but the notes that use it keep it.</summary>
		/// <exception cref="NotFoundException">The category does not exist or belongs to another user.</exception>
		Task<Categoria> CambiarEstadoAsync(Guid usuarioId, Guid id, bool activar, CancellationToken cancellationToken = default);

		/// <summary>Deletes a category without notes, together with its concepts.</summary>
		/// <exception cref="NotFoundException">The category does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">It has notes: it can only be deactivated.</exception>
		Task EliminarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default);
	}
}
