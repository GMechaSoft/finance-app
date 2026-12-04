using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using FluentValidation;
using MediatR;

namespace Finance.Application.Features.Usuarios
{
	public sealed class RegistrarUsuarioCommandHandler : IRequestHandler<RegistrarUsuarioCommand, PerfilUsuarioDto>
	{
		private IUsuarioService UsuarioService { get; }
		private IHasherProvider Hasher { get; }
		private IMapper Mapper { get; }

		public RegistrarUsuarioCommandHandler(IUsuarioService usuarioService, IHasherProvider hasher, IMapper mapper)
		{
			UsuarioService = usuarioService;
			Hasher = hasher;
			Mapper = mapper;
		}

		public async Task<PerfilUsuarioDto> Handle(RegistrarUsuarioCommand request, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(request);

			// 1. Validaciones iniciales: política de la contraseña en claro y confirmación.
			var validador = new RegistrarUsuarioCommandValidationRule();
			await validador.ValidateAsync(request, options =>
			{
				options.IncludeRuleSets(ValidationRuleSets.PARA_CREAR);
				options.ThrowOnFailures();
			}, cancellationToken);

			// 2. El dominio solo recibe el hash; el constructor de creación valida el resto.
			// No se usa AutoMapper aquí porque el mapeo necesita el hasher.
			var usuario = new Usuario(request.Name, request.UserName, request.Email, Hasher.Hash(request.Contrasenia));

			// 3. Servicio de dominio: comprueba duplicados y guarda.
			var usuarioRegistrado = await UsuarioService.RegistrarUsuarioAsync(usuario, cancellationToken);

			// 4. Modelo → DTO, sin la contraseña.
			return Mapper.Map<Usuario, PerfilUsuarioDto>(usuarioRegistrado);
		}
	}
}
