using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Categorias;

internal sealed class ActualizarCategoriaCommandHandler : IRequestHandler<ActualizarCategoriaCommand, CategoriaDto>
{
	private readonly ICategoriaService _categoriaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ActualizarCategoriaCommandHandler(ICategoriaService categoriaService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_categoriaService = categoriaService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<CategoriaDto> Handle(ActualizarCategoriaCommand command, CancellationToken cancellationToken)
	{
		await new CategoriaValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_MODIFICAR, cancellationToken);
		return _mapper.Map<CategoriaDto>(await _categoriaService.ActualizarAsync(_usuarioActual.UserId, command.Id, command.Nombre, cancellationToken));
	}
}
