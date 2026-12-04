using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Personas;

internal sealed class ObtenerPersonaQueryHandler : IRequestHandler<ObtenerPersonaQuery, PersonaDto>
{
	private readonly IPersonaService _personaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ObtenerPersonaQueryHandler(IPersonaService personaService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_personaService = personaService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<PersonaDto> Handle(ObtenerPersonaQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<PersonaDto>(await _personaService.ObtenerPorIdAsync(_usuarioActual.UserId, query.Id, cancellationToken));
}
