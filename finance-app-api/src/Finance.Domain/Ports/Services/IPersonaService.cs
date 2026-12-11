using Finance.Domain.Models;
using Finance.Domain.Sdk.Exceptions;

namespace Finance.Domain.Ports.Services
{
	/// <summary>
	/// Use cases of <see cref="Persona"/>. Every method works only on the persons of <c>usuarioId</c>:
	/// a person of another user is reported as missing.
	/// </summary>
	public interface IPersonaService
	{
		/// <summary>Stores a new person for its <see cref="Persona.UsuarioId"/>.</summary>
		/// <returns>The stored person, with its id.</returns>
		Task<Persona> RegistrarAsync(Persona persona, CancellationToken cancellationToken = default);

		/// <summary>Gets a person of the user.</summary>
		/// <exception cref="NotFoundException">The person does not exist or belongs to another user.</exception>
		Task<Persona> ObtenerPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default);

		/// <summary>Gets every person of the user.</summary>
		Task<Persona[]> ListarAsync(Guid usuarioId, CancellationToken cancellationToken = default);

		/// <summary>Updates the names of a person of the user (see <see cref="Persona.Actualizar"/>).</summary>
		/// <exception cref="NotFoundException">The person does not exist or belongs to another user.</exception>
		Task<Persona> ActualizarAsync(Guid usuarioId, Guid id, string? nombre, string? segundoNombre, string? primerApellido, string? segundoApellido, CancellationToken cancellationToken = default);

		/// <summary>Deletes a person of the user that has no accounts.</summary>
		/// <exception cref="NotFoundException">The person does not exist or belongs to another user.</exception>
		/// <exception cref="ConflictException">The person still has accounts.</exception>
		Task EliminarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default);
	}
}
