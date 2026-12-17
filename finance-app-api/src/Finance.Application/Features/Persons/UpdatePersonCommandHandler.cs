using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Persons;

internal sealed class UpdatePersonCommandHandler : IRequestHandler<UpdatePersonCommand, PersonDto>
{
	private readonly IPersonService _personService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public UpdatePersonCommandHandler(IPersonService personService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_personService = personService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<PersonDto> Handle(UpdatePersonCommand command, CancellationToken cancellationToken)
	{
		await new PersonValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_UPDATE, cancellationToken);

		Person updated = await _personService.UpdateAsync(
			_currentUser.UserId, command.Id, command.Name, command.MiddleName, command.FirstSurname, command.SecondSurname, cancellationToken);
		return _mapper.Map<PersonDto>(updated);
	}
}
