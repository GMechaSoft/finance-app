using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.CuentasContables;

internal sealed class ListarCuentasContablesQueryHandler : IRequestHandler<ListarCuentasContablesQuery, CuentaContableDto[]>
{
	private readonly ICuentaContableService _cuentaContableService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ListarCuentasContablesQueryHandler(ICuentaContableService cuentaContableService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_cuentaContableService = cuentaContableService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<CuentaContableDto[]> Handle(ListarCuentasContablesQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<CuentaContableDto[]>(await _cuentaContableService.ListarAsync(_usuarioActual.UserId, query.PersonaId, cancellationToken));
}
