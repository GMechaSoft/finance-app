using AutoMapper;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using MediatR;

namespace Finance.Application.Features.Personas;

internal sealed class RegistrarPersonaCommandHandler : IRequestHandler<RegistrarPersonaCommand, PersonaDto>
{
	private readonly IPersonaService _personaService;
	private readonly ICurrentUserProvider _usuarioActual;
	private readonly IMapper _mapper;

	public RegistrarPersonaCommandHandler(IPersonaService personaService, ICurrentUserProvider usuarioActual, IMapper mapper)
	{
		_personaService = personaService;
		_usuarioActual = usuarioActual;
		_mapper = mapper;
	}

	public async Task<PersonaDto> Handle(RegistrarPersonaCommand command, CancellationToken cancellationToken)
	{
		await new PersonaValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.PARA_CREAR, cancellationToken);

		// Built here, not with AutoMapper: the owner comes from the session, not from the request.
		var persona = new Persona(_usuarioActual.UserId, command.Nombre, command.SegundoNombre, command.PrimerApellido, command.SegundoApellido);
		Persona registrada = await _personaService.RegistrarAsync(persona, cancellationToken);
		return _mapper.Map<PersonaDto>(registrada);
	}
}
