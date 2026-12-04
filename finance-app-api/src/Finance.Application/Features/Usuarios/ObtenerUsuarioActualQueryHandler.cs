using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Usuarios;

internal sealed class ObtenerUsuarioActualQueryHandler : IRequestHandler<ObtenerUsuarioActualQuery, PerfilUsuarioDto>
{
	private readonly IUsuarioService _usuarioService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ObtenerUsuarioActualQueryHandler(IUsuarioService usuarioService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_usuarioService = usuarioService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<PerfilUsuarioDto> Handle(ObtenerUsuarioActualQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<PerfilUsuarioDto>(await _usuarioService.ObtenerPorIdAsync(_usuarioActual.UserId, cancellationToken));
}
