using AutoMapper;
using Finance.Application.ValidationRule;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using FluentValidation;
using MediatR;

namespace Finance.Application.Features.Usuarios
{
	public sealed class RegistrarUsuarioCommandHandler : IRequestHandler<RegistrarUsuarioCommand, UsuarioDto>
	{


		private IUsuarioService UsuarioService { get; }
		private IMapper Mapper { get; }

		public RegistrarUsuarioCommandHandler(IUsuarioService usuarioService, IMapper mapper)
		{
			UsuarioService = usuarioService;
			Mapper = mapper;
		}

		public async Task<UsuarioDto> Handle(RegistrarUsuarioCommand request, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(request);

			var validador = new UsuarioValidationRule();
			await validador.ValidateAsync(request, options =>
			{
				options.IncludeRuleSets(ValidationRuleSets.PARA_CREAR);
				options.ThrowOnFailures();
			}, cancellationToken);

			// Map Request → Domain Model (with hashed password)
			var usuario = Mapper.Map<RegistrarUsuarioCommand, Usuario>(request);

			// Delegate to domain service
			var usuarioRegistrado = await UsuarioService.RegistrarUsuarioAsync(usuario, cancellationToken);

			// Map Domain → DTO (password stripped by AutoMapper reverse map)
			return Mapper.Map<Usuario, UsuarioDto>(usuarioRegistrado);
		}
	}
}
