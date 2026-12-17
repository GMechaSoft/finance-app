using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Resources;
using Finance.Domain.Sdk.Exceptions;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	/// <inheritdoc cref="IUsuarioService"/>
	[Service]
	public sealed class UsuarioService : Service, IUsuarioService
	{
		private readonly IUsuarioRepository _usuarioRepository;
		private readonly ICategoriaRepository _categoriaRepository;
		private readonly IHasherProvider _hasher;

		/// <summary>Creates the service with its repositories, the password hasher and the logger.</summary>
		public UsuarioService(IUsuarioRepository usuarioRepository, ICategoriaRepository categoriaRepository, IHasherProvider hasher, ILoggerService logger)
			: base(logger)
		{
			_usuarioRepository = usuarioRepository;
			_categoriaRepository = categoriaRepository;
			_hasher = hasher;
		}

		/// <inheritdoc />
		public async Task<Usuario> RegistrarUsuarioAsync(Usuario usuario, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(usuario);
			if (await _usuarioRepository.ExisteNombreUsuarioAsync(usuario.NombreUsuario, cancellationToken))
				throw new ConflictException(MensajesDeValidacion.NombreUsuarioDuplicado);

			if (await _usuarioRepository.ExisteEmailAsync(usuario.Email, cancellationToken))
				throw new ConflictException(MensajesDeValidacion.EmailDuplicado);

			var saved = await _usuarioRepository.SaveAsync(usuario, cancellationToken);
			foreach (string nombre in Categoria.NombresIniciales)
				await _categoriaRepository.SaveAsync(new Categoria(saved.Id, nombre), cancellationToken);

			// One unit of work: the user and its categories are stored together. The category repository commits it because
			// the Dapper user repository writes at once and has nothing left to save.
			await _categoriaRepository.SaveChangesAsync(cancellationToken);
			return saved;
		}

		/// <inheritdoc />
		public async Task<Usuario> AutenticarAsync(string? identificador, string? contrasenia, CancellationToken cancellationToken = default)
		{
			string? normalizado = Usuario.NormalizarIdentificador(identificador);

			Usuario? usuario = normalizado is null
				? null
				: await _usuarioRepository.ObtenerPorIdentificadorAsync(normalizado, cancellationToken);

			if (usuario is null)
			{
				// Spend the same time as a real check, so the response time does not tell which user names exist.
				if (contrasenia is not null) _hasher.Hash(contrasenia);
				throw new UnauthorizedException(MensajesDeValidacion.CredencialesInvalidas);
			}

			if (contrasenia is null || !_hasher.Verify(contrasenia, usuario.Contrasenia) || !usuario.EsActivo)
				throw new UnauthorizedException(MensajesDeValidacion.CredencialesInvalidas);

			return usuario;
		}

		/// <inheritdoc />
		public Task<Usuario> ObtenerPorIdAsync(Guid id, CancellationToken cancellationToken = default)
			=> GetRequiredAsync(_usuarioRepository, id, cancellationToken);
	}
}
