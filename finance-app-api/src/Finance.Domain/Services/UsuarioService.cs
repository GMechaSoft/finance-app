using Finance.Domain.Services;
using Finance.Domain.Models;
using Finance.Domain.Ports.Repositories;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Services;

namespace Finance.Domain.Services
{
	[Service]
	public sealed class UsuarioService : Service, IUsuarioService
	{
		private readonly IUsuarioRepository _usuarioRepository;

		public UsuarioService(IUsuarioRepository usuarioRepository, ILoggerService logger)
			: base(logger)
		{
			_usuarioRepository = usuarioRepository;
		}

		public async Task<Usuario> RegistrarUsuarioAsync(Usuario usuario, CancellationToken cancellationToken = default)
		{
			// Check uniqueness
			if (await _usuarioRepository.ExisteNombreUsuarioAsync(usuario.NombreUsuario, cancellationToken))
				throw new InvalidOperationException("El nombre de usuario ya está registrado.");

			if (await _usuarioRepository.ExisteEmailAsync(usuario.Email, cancellationToken))
				throw new InvalidOperationException("El email ya está registrado.");



			// Hash the password BEFORE mapping to domain model
			// var hashedPassword = HasherHelper.ToSha256(usuario.Contrasenia);


			// Persist
			var saved = await _usuarioRepository.SaveAsync(usuario, cancellationToken);
			await _usuarioRepository.SaveChangesAsync(cancellationToken);
			return saved;
		}
	}
}
