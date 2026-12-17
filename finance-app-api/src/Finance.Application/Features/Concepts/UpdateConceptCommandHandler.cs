using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Concepts;

internal sealed class UpdateConceptCommandHandler : IRequestHandler<UpdateConceptCommand, ConceptDto>
{
	private readonly IConceptService _conceptService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public UpdateConceptCommandHandler(IConceptService conceptService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_conceptService = conceptService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<ConceptDto> Handle(UpdateConceptCommand command, CancellationToken cancellationToken)
	{
		await new ConceptValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_UPDATE, cancellationToken);
		return _mapper.Map<ConceptDto>(await _conceptService.UpdateAsync(_currentUser.UserId, command.Id, command.Name, cancellationToken));
	}
}
