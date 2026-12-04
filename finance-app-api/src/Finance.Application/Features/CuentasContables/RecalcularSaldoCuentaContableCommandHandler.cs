using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.CuentasContables;

internal sealed class RecalcularSaldoCuentaContableCommandHandler : IRequestHandler<RecalcularSaldoCuentaContableCommand, CuentaContableDto>
{
	private readonly ICuentaContableService _cuentaContableService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public RecalcularSaldoCuentaContableCommandHandler(ICuentaContableService cuentaContableService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_cuentaContableService = cuentaContableService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<CuentaContableDto> Handle(RecalcularSaldoCuentaContableCommand command, CancellationToken cancellationToken)
		=> _mapper.Map<CuentaContableDto>(await _cuentaContableService.RecalcularSaldoAsync(_usuarioActual.UserId, command.Id, cancellationToken));
}
