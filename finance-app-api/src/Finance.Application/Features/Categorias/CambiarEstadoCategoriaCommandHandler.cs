using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Categorias;

internal sealed class CambiarEstadoCategoriaCommandHandler : IRequestHandler<CambiarEstadoCategoriaCommand, CategoriaDto>
{
	private readonly ICategoriaService _categoriaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public CambiarEstadoCategoriaCommandHandler(ICategoriaService categoriaService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_categoriaService = categoriaService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<CategoriaDto> Handle(CambiarEstadoCategoriaCommand command, CancellationToken cancellationToken)
		=> _mapper.Map<CategoriaDto>(await _categoriaService.CambiarEstadoAsync(_usuarioActual.UserId, command.Id, command.Activar, cancellationToken));
}
