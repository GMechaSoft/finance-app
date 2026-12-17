using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Categorias;

internal sealed class ListarCategoriasQueryHandler : IRequestHandler<ListarCategoriasQuery, CategoriaDto[]>
{
	private readonly ICategoriaService _categoriaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ListarCategoriasQueryHandler(ICategoriaService categoriaService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_categoriaService = categoriaService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<CategoriaDto[]> Handle(ListarCategoriasQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<CategoriaDto[]>(await _categoriaService.ListarAsync(_usuarioActual.UserId, cancellationToken));
}
