using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Personas;

internal sealed class EliminarPersonaCommandHandler : IRequestHandler<EliminarPersonaCommand>
{
	private readonly IPersonaService _personaService;
	private readonly ICurrentUserProvider _usuarioActual;

	public EliminarPersonaCommandHandler(IPersonaService personaService, ICurrentUserProvider usuarioActual)
	{
		_personaService = personaService;
		_usuarioActual = usuarioActual;
	}

	public Task Handle(EliminarPersonaCommand command, CancellationToken cancellationToken)
		=> _personaService.EliminarAsync(_usuarioActual.UserId, command.Id, cancellationToken);
}
