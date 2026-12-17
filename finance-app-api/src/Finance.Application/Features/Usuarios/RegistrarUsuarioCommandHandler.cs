using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using FluentValidation;
using MediatR;

namespace Finance.Application.Features.Usuarios
{
	/// <summary>Validates the registration, hashes the password and stores the user through <see cref="IUsuarioService"/>.</summary>
	public sealed class RegistrarUsuarioCommandHandler : IRequestHandler<RegistrarUsuarioCommand, PerfilUsuarioDto>
	{
		private IUsuarioService UsuarioService { get; }
		private IHasherProvider Hasher { get; }
		private IMapper Mapper { get; }

		/// <summary>Creates the handler with its dependencies.</summary>
		public RegistrarUsuarioCommandHandler(IUsuarioService usuarioService, IHasherProvider hasher, IMapper mapper)
		{
			UsuarioService = usuarioService;
			Hasher = hasher;
			Mapper = mapper;
		}

		/// <inheritdoc />
		public async Task<PerfilUsuarioDto> Handle(RegistrarUsuarioCommand request, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(request);

			// 1. First validation: policy of the plaintext password and its confirmation.
			var validador = new RegistrarUsuarioCommandValidationRule();
			await validador.ValidateAsync(request, options =>
			{
				options.IncludeRuleSets(ValidationRuleSets.PARA_CREAR);
				options.ThrowOnFailures();
			}, cancellationToken);

			// 2. The domain only receives the hash; the create constructor validates the rest.
			// AutoMapper is not used here because the mapping needs the hasher. Without a password there is no hash,
			// and the domain answers that it is required.
			string? hash = request.Contrasenia is null ? null : Hasher.Hash(request.Contrasenia);
			var usuario = new Usuario(request.Name, request.UserName, request.Email, hash);

			// 3. Domain service: checks for duplicates and stores.
			var usuarioRegistrado = await UsuarioService.RegistrarUsuarioAsync(usuario, cancellationToken);

			// 4. Model → DTO, without the password.
			return Mapper.Map<Usuario, PerfilUsuarioDto>(usuarioRegistrado);
		}
	}
}
