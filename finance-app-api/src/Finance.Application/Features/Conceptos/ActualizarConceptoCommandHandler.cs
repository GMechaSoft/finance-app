using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Conceptos;

internal sealed class ActualizarConceptoCommandHandler : IRequestHandler<ActualizarConceptoCommand, ConceptoDto>
{
	private readonly IConceptoService _conceptoService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ActualizarConceptoCommandHandler(IConceptoService conceptoService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_conceptoService = conceptoService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<ConceptoDto> Handle(ActualizarConceptoCommand command, CancellationToken cancellationToken)
	{
		await new ConceptoValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_MODIFICAR, cancellationToken);
		return _mapper.Map<ConceptoDto>(await _conceptoService.ActualizarAsync(_usuarioActual.UserId, command.Id, command.Nombre, cancellationToken));
	}
}
