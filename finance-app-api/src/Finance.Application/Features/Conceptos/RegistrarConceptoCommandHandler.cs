using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Conceptos;

internal sealed class RegistrarConceptoCommandHandler : IRequestHandler<RegistrarConceptoCommand, ConceptoDto>
{
	private readonly IConceptoService _conceptoService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public RegistrarConceptoCommandHandler(IConceptoService conceptoService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_conceptoService = conceptoService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<ConceptoDto> Handle(RegistrarConceptoCommand command, CancellationToken cancellationToken)
	{
		await new ConceptoValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_CREAR, cancellationToken);

		var concepto = new Concepto(command.CategoriaId, command.Nombre);
		return _mapper.Map<ConceptoDto>(await _conceptoService.RegistrarAsync(_usuarioActual.UserId, concepto, cancellationToken));
	}
}
