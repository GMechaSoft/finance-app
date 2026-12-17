using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Conceptos;

internal sealed class CambiarEstadoConceptoCommandHandler : IRequestHandler<CambiarEstadoConceptoCommand, ConceptoDto>
{
	private readonly IConceptoService _conceptoService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public CambiarEstadoConceptoCommandHandler(IConceptoService conceptoService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_conceptoService = conceptoService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<ConceptoDto> Handle(CambiarEstadoConceptoCommand command, CancellationToken cancellationToken)
		=> _mapper.Map<ConceptoDto>(await _conceptoService.CambiarEstadoAsync(_usuarioActual.UserId, command.Id, command.Activar, cancellationToken));
}
