using AutoMapper;
using Clean.Sdk.Application.Handlers;
using Finance.Application.Dtos;
using Finance.Application.ValidationRule;
using Finance.Application.ValidationRules;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using FluentValidation;
using MediatR;

namespace Finance.Application.Handlers.Usuarios
{
	[AplicacionHandler]
	public sealed class RegistrarUsuarioRequestHandler : IRequestHandler<RegistrarUsuarioRequest, UsuarioDto>
	{

		private IMapper Mapper => _mapper.Value;
		private readonly Lazy<IMapper> _mapper;
		private IUsuarioService UsuarioService => _usuarioService.Value;
		private readonly Lazy<IUsuarioService> _usuarioService;

		public RegistrarUsuarioRequestHandler(Lazy<IUsuarioService> usuarioService, Lazy<IMapper> mapper)
		{
			_usuarioService = usuarioService;
			_mapper = mapper;
		}

		public async Task<UsuarioDto> Handle(RegistrarUsuarioRequest request, CancellationToken cancellationToken = default)
		{
			ArgumentNullException.ThrowIfNull(request);

			var validador = new UsuarioValidationRule();
			await validador.ValidateAsync(request, options =>
			{
				options.IncludeRuleSets(ValidationRuleSets.PARA_CREAR);
				options.ThrowOnFailures();
			}, cancellationToken);

			// Map Request → Domain Model (with hashed password)
			var usuario = Mapper.Map<RegistrarUsuarioRequest, Usuario>(request);

			// Delegate to domain service
			var usuarioRegistrado = await UsuarioService.RegistrarUsuarioAsync(usuario, cancellationToken);

			// Map Domain → DTO (password stripped by AutoMapper reverse map)
			return Mapper.Map<Usuario, UsuarioDto>(usuarioRegistrado);
		}
	}
}
