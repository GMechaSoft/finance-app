using AutoMapper;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Concepts;

internal sealed class ChangeConceptStatusCommandHandler : IRequestHandler<ChangeConceptStatusCommand, ConceptDto>
{
	private readonly IConceptService _conceptService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public ChangeConceptStatusCommandHandler(IConceptService conceptService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_conceptService = conceptService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<ConceptDto> Handle(ChangeConceptStatusCommand command, CancellationToken cancellationToken)
		=> _mapper.Map<ConceptDto>(await _conceptService.ChangeStatusAsync(_currentUser.UserId, command.Id, command.Activate, cancellationToken));
}
