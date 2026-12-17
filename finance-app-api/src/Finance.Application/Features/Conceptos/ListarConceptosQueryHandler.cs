using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Conceptos;

internal sealed class ListarConceptosQueryHandler : IRequestHandler<ListarConceptosQuery, ConceptoDto[]>
{
	private readonly IConceptoService _conceptoService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ListarConceptosQueryHandler(IConceptoService conceptoService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_conceptoService = conceptoService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<ConceptoDto[]> Handle(ListarConceptosQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<ConceptoDto[]>(await _conceptoService.ListarAsync(_usuarioActual.UserId, query.CategoriaId, cancellationToken));
}
