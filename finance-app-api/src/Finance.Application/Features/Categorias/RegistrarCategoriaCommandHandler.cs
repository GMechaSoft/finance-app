using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Categorias;

internal sealed class RegistrarCategoriaCommandHandler : IRequestHandler<RegistrarCategoriaCommand, CategoriaDto>
{
	private readonly ICategoriaService _categoriaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public RegistrarCategoriaCommandHandler(ICategoriaService categoriaService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_categoriaService = categoriaService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<CategoriaDto> Handle(RegistrarCategoriaCommand command, CancellationToken cancellationToken)
	{
		await new CategoriaValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_CREAR, cancellationToken);

		// The owner comes from the session, not from the request.
		var categoria = new Categoria(_usuarioActual.UserId, command.Nombre);
		return _mapper.Map<CategoriaDto>(await _categoriaService.RegistrarAsync(categoria, cancellationToken));
	}
}
