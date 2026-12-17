using AutoMapper;
using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Concepts;

internal sealed class CreateConceptCommandHandler : IRequestHandler<CreateConceptCommand, ConceptDto>
{
	private readonly IConceptService _conceptService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IMapper _mapper;

	public CreateConceptCommandHandler(IConceptService conceptService, ICurrentUserProvider currentUser, IMapper mapper)
	{
		_conceptService = conceptService;
		_currentUser = currentUser;
		_mapper = mapper;
	}

	public async Task<ConceptDto> Handle(CreateConceptCommand command, CancellationToken cancellationToken)
	{
		await new ConceptValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		var concept = new Concept(command.CategoryId, command.Name);
		return _mapper.Map<ConceptDto>(await _conceptService.CreateAsync(_currentUser.UserId, concept, cancellationToken));
	}
}
