using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.CuentasContables;

internal sealed class EliminarCuentaContableCommandHandler : IRequestHandler<EliminarCuentaContableCommand>
{
	private readonly ICuentaContableService _cuentaContableService;
	private readonly ICurrentUserProvider _usuarioActual;

	public EliminarCuentaContableCommandHandler(ICuentaContableService cuentaContableService, ICurrentUserProvider usuarioActual)
	{
		_cuentaContableService = cuentaContableService;
		_usuarioActual = usuarioActual;
	}

	public Task Handle(EliminarCuentaContableCommand command, CancellationToken cancellationToken)
		=> _cuentaContableService.EliminarAsync(_usuarioActual.UserId, command.Id, cancellationToken);
}
