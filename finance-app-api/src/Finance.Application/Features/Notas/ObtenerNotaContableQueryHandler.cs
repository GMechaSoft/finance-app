using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Notas;

internal sealed class ObtenerNotaContableQueryHandler : IRequestHandler<ObtenerNotaContableQuery, NotaContableDto>
{
	private readonly INotaContableService _notaContableService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ObtenerNotaContableQueryHandler(INotaContableService notaContableService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_notaContableService = notaContableService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<NotaContableDto> Handle(ObtenerNotaContableQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<NotaContableDto>(await _notaContableService.ObtenerPorIdAsync(_usuarioActual.UserId, query.Id, cancellationToken));
}
