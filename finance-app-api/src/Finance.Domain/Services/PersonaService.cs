using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IPersonaService"/>
	[Service]
	public sealed class PersonaService : Service, IPersonaService
	{
		private readonly IPersonaRepository _personaRepository;
		private readonly ICuentaContableRepository _cuentaContableRepository;

		/// <summary>Creates the service with its repositories and logger.</summary>
		public PersonaService(IPersonaRepository personaRepository, ICuentaContableRepository cuentaContableRepository, ILoggerService logger)
			: base(logger)
		{
			_personaRepository = personaRepository;
			_cuentaContableRepository = cuentaContableRepository;
		}

		/// <inheritdoc />
		public async Task<Persona> RegistrarAsync(Persona persona, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(persona);
			Persona registrada = await _personaRepository.SaveAsync(persona, cancellationToken);
			await _personaRepository.SaveChangesAsync(cancellationToken);
			return registrada;
		}

		/// <inheritdoc />
		public async Task<Persona> ObtenerPorIdAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
			=> Required(await _personaRepository.ObtenerDelUsuarioAsync(usuarioId, id, cancellationToken), id);

		/// <inheritdoc />
		public Task<Persona[]> ListarAsync(Guid usuarioId, CancellationToken cancellationToken = default)
			=> _personaRepository.ListarDelUsuarioAsync(usuarioId, cancellationToken);

		/// <inheritdoc />
		public async Task<Persona> ActualizarAsync(Guid usuarioId, Guid id, string? nombre, string? segundoNombre, string? primerApellido, string? segundoApellido, CancellationToken cancellationToken = default)
		{
			Persona persona = await ObtenerPorIdAsync(usuarioId, id, cancellationToken);
			persona.Actualizar(nombre, segundoNombre, primerApellido, segundoApellido);
			Persona actualizada = await _personaRepository.UpdateAsync(persona, cancellationToken);
			await _personaRepository.SaveChangesAsync(cancellationToken);
			return actualizada;
		}

		/// <inheritdoc />
		public async Task EliminarAsync(Guid usuarioId, Guid id, CancellationToken cancellationToken = default)
		{
			await ObtenerPorIdAsync(usuarioId, id, cancellationToken);
			// Accounts keep the financial history: they must be deleted explicitly first (the FK is Restrict too).
			if (await _cuentaContableRepository.ExistenPorPersonaIdAsync(id, cancellationToken))
				throw new ConflictException(MensajesDeValidacion.PersonaConCuentas);

			await _personaRepository.DeleteByIdAsync(id, cancellationToken);
			await _personaRepository.SaveChangesAsync(cancellationToken);
		}
	}
}
