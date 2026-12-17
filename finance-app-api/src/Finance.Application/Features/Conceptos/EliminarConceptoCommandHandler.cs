using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Conceptos;

internal sealed class EliminarConceptoCommandHandler : IRequestHandler<EliminarConceptoCommand>
{
	private readonly IConceptoService _conceptoService;
	private readonly ICurrentUserProvider _usuarioActual;

	public EliminarConceptoCommandHandler(IConceptoService conceptoService, ICurrentUserProvider usuarioActual)
	{
		_conceptoService = conceptoService;
		_usuarioActual = usuarioActual;
	}

	public Task Handle(EliminarConceptoCommand command, CancellationToken cancellationToken)
		=> _conceptoService.EliminarAsync(_usuarioActual.UserId, command.Id, cancellationToken);
}
