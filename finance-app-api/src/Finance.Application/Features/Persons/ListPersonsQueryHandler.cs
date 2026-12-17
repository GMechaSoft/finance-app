using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Persons;

internal sealed class ListPersonsQueryHandler : IRequestHandler<ListPersonsQuery, PersonDto[]>
{
	private readonly IPersonService _personService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public ListPersonsQueryHandler(IPersonService personService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_personService = personService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<PersonDto[]> Handle(ListPersonsQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<PersonDto[]>(await _personService.ListAsync(_currentUser.UserId, cancellationToken));
}
