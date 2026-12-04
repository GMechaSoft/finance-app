using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Usuarios;

internal sealed class IniciarSesionCommandHandler : IRequestHandler<IniciarSesionCommand, SesionDto>
{
	private readonly IUsuarioService _usuarioService;
	private readonly ITokenProvider _tokenProvider;
	private readonly IMapper _mapper;

	public IniciarSesionCommandHandler(IUsuarioService usuarioService, ITokenProvider tokenProvider, IMapper mapper)
	{
		_usuarioService = usuarioService;
		_tokenProvider = tokenProvider;
		_mapper = mapper;
	}

	public async Task<SesionDto> Handle(IniciarSesionCommand command, CancellationToken cancellationToken)
	{
		await new IniciarSesionCommandValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_CREAR, cancellationToken);

		Usuario usuario = await _usuarioService.AutenticarAsync(command.Identificador, command.Contrasenia, cancellationToken);
		AccessToken token = _tokenProvider.CreateToken(usuario.Id, usuario.NombreUsuario);
		return new SesionDto
		{
			Token = token.Token,
			ExpiraEn = token.ExpiresAt,
			Usuario = _mapper.Map<PerfilUsuarioDto>(usuario)
		};
	}
}
