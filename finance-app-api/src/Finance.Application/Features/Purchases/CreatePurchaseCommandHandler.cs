using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using Finance.Domain.Sdk.Validations;
using MediatR;

namespace Finance.Application.Features.Purchases;

internal sealed class CreatePurchaseCommandHandler : IRequestHandler<CreatePurchaseCommand, PurchaseDto>
{
	private readonly ICardPurchaseService _cardPurchaseService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IDateTimeProvider _clock;

	public CreatePurchaseCommandHandler(ICardPurchaseService cardPurchaseService, ICurrentUserProvider currentUser, IDateTimeProvider clock)
	{
		_cardPurchaseService = cardPurchaseService;
		_currentUser = currentUser;
		_clock = clock;
	}

	public async Task<PurchaseDto> Handle(CreatePurchaseCommand command, CancellationToken cancellationToken)
	{
		await new PurchaseValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_CREATE, cancellationToken);

		CardPurchase purchase = await _cardPurchaseService.CreateAsync(
			_currentUser.UserId, Validated.Required(command.AccountId), command.Amount, command.Date, command.Description, command.Plan, command.CategoryId, command.ConceptId, cancellationToken);
		return PurchaseDto.From(purchase, DateOnly.FromDateTime(_clock.Today));
	}
}
