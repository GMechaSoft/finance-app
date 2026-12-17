using AutoMapper;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using MediatR;

namespace Finance.Application.Features.Persons;

internal sealed class CreatePersonCommandHandler : IRequestHandler<CreatePersonCommand, PersonDto>
{
	private readonly IPersonService _personService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public CreatePersonCommandHandler(IPersonService personService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_personService = personService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<PersonDto> Handle(CreatePersonCommand command, CancellationToken cancellationToken)
	{
		await new PersonValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		// Built here, not with AutoMapper: the owner comes from the session, not from the request.
		var person = new Person(_currentUser.UserId, command.Name, command.MiddleName, command.FirstSurname, command.SecondSurname);
		Person registered = await _personService.CreateAsync(person, cancellationToken);
		return _mapper.Map<PersonDto>(registered);
	}
}
