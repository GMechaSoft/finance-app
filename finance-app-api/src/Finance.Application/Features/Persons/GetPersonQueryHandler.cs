using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Persons;

internal sealed class GetPersonQueryHandler : IRequestHandler<GetPersonQuery, PersonDto>
{
	private readonly IPersonService _personService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public GetPersonQueryHandler(IPersonService personService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_personService = personService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<PersonDto> Handle(GetPersonQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<PersonDto>(await _personService.GetByIdAsync(_currentUser.UserId, query.Id, cancellationToken));
}
