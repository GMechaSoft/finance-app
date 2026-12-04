using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Personas;

internal sealed class ActualizarPersonaCommandHandler : IRequestHandler<ActualizarPersonaCommand, PersonaDto>
{
	private readonly IPersonaService _personaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public ActualizarPersonaCommandHandler(IPersonaService personaService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_personaService = personaService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<PersonaDto> Handle(ActualizarPersonaCommand command, CancellationToken cancellationToken)
	{
		await new PersonaValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_MODIFICAR, cancellationToken);

		Persona actualizada = await _personaService.ActualizarAsync(
			_usuarioActual.UserId, command.Id, command.Nombre, command.SegundoNombre, command.PrimerApellido, command.SegundoApellido, cancellationToken);
		return _mapper.Map<PersonaDto>(actualizada);
	}
}
