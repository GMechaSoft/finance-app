using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Notas;

internal sealed class ListarNotasContablesQueryHandler : IRequestHandler<ListarNotasContablesQuery, NotaContableDto[]>
{
	private readonly INotaContableService _notaContableService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ListarNotasContablesQueryHandler(INotaContableService notaContableService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_notaContableService = notaContableService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<NotaContableDto[]> Handle(ListarNotasContablesQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<NotaContableDto[]>(await _notaContableService.ListarAsync(_usuarioActual.UserId, query.CuentaId, cancellationToken));
}
