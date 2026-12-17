using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Concepts;

internal sealed class ListConceptsQueryHandler : IRequestHandler<ListConceptsQuery, ConceptDto[]>
{
	private readonly IConceptService _conceptService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public ListConceptsQueryHandler(IConceptService conceptService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_conceptService = conceptService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<ConceptDto[]> Handle(ListConceptsQuery query, CancellationToken cancellationToken)
		=> _mapper.Map<ConceptDto[]>(await _conceptService.ListAsync(_currentUser.UserId, query.CategoryId, cancellationToken));
}
