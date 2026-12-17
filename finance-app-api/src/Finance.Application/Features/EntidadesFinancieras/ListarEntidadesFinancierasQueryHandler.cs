using AutoMapper;
using Finance.Domain.Ports.Services;
using MediatR;

namespace Finance.Application.Features.EntidadesFinancieras;

internal sealed class ListarEntidadesFinancierasQueryHandler : IRequestHandler<ListarEntidadesFinancierasQuery, EntidadFinancieraDto[]>
{
	private readonly IEntidadFinancieraService _entidadFinancieraService;
	private readonly IMapper _mapper;

	public ListarEntidadesFinancierasQueryHandler(IEntidadFinancieraService entidadFinancieraService, IMapper mapper)
	{
		_entidadFinancieraService = entidadFinancieraService;
		_mapper = mapper;
	}

	public async Task<EntidadFinancieraDto[]> Handle(ListarEntidadesFinancierasQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<EntidadFinancieraDto[]>(await _entidadFinancieraService.ListarAsync(cancellationToken));
}
