using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Categorias;

internal sealed class EliminarCategoriaCommandHandler : IRequestHandler<EliminarCategoriaCommand>
{
	private readonly ICategoriaService _categoriaService;
	private readonly ICurrentUserProvider _usuarioActual;

	public EliminarCategoriaCommandHandler(ICategoriaService categoriaService, ICurrentUserProvider usuarioActual)
	{
		_categoriaService = categoriaService;
		_usuarioActual = usuarioActual;
	}

	public Task Handle(EliminarCategoriaCommand command, CancellationToken cancellationToken)
		=> _categoriaService.EliminarAsync(_usuarioActual.UserId, command.Id, cancellationToken);
}
