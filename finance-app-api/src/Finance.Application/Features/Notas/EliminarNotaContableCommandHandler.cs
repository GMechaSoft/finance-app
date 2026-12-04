using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Notas;

internal sealed class EliminarNotaContableCommandHandler : IRequestHandler<EliminarNotaContableCommand>
{
	private readonly INotaContableService _notaContableService;
	private readonly ICurrentUserProvider _usuarioActual;

	public EliminarNotaContableCommandHandler(INotaContableService notaContableService, ICurrentUserProvider usuarioActual)
	{
		_notaContableService = notaContableService;
		_usuarioActual = usuarioActual;
	}

	public Task Handle(EliminarNotaContableCommand command, CancellationToken cancellationToken)
		=> _notaContableService.EliminarAsync(_usuarioActual.UserId, command.Id, cancellationToken);
}
