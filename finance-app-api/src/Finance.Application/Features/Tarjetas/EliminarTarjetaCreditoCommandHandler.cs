using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Tarjetas;

internal sealed class EliminarTarjetaCreditoCommandHandler : IRequestHandler<EliminarTarjetaCreditoCommand>
{
	private readonly ITarjetaCreditoService _tarjetaCreditoService;
	private readonly ICurrentUserProvider _usuarioActual;

	public EliminarTarjetaCreditoCommandHandler(ITarjetaCreditoService tarjetaCreditoService, ICurrentUserProvider usuarioActual)
	{
		_tarjetaCreditoService = tarjetaCreditoService;
		_usuarioActual = usuarioActual;
	}

	public Task Handle(EliminarTarjetaCreditoCommand command, CancellationToken cancellationToken)
		=> _tarjetaCreditoService.EliminarAsync(_usuarioActual.UserId, command.CuentaId, cancellationToken);
}
