using Finance.Application.Sdk.Validations;
using Finance.Domain.Models;
using Finance.Domain.Ports.Services;
using Finance.Domain.Sdk.Ports;
using Finance.Domain.Sdk.Ports.Providers;
using MediatR;

namespace Finance.Application.Features.Purchases;

internal sealed class UpdatePurchaseCommandHandler : IRequestHandler<UpdatePurchaseCommand, PurchaseDto>
{
	private readonly ICardPurchaseService _cardPurchaseService;
	private readonly ICurrentUserProvider _currentUser;
	private readonly IDateTimeProvider _clock;

	public UpdatePurchaseCommandHandler(ICardPurchaseService cardPurchaseService, ICurrentUserProvider currentUser, IDateTimeProvider clock)
	{
		_cardPurchaseService = cardPurchaseService;
		_currentUser = currentUser;
		_clock = clock;
	}

	public async Task<PurchaseDto> Handle(UpdatePurchaseCommand command, CancellationToken cancellationToken)
	{
		await new PurchaseValidationRules().ValidateAndThrowAsync(command, ValidationRuleSets.FOR_UPDATE, cancellationToken);

		CardPurchase purchase = await _cardPurchaseService.UpdateAsync(
			_currentUser.UserId, command.Id, command.Amount, command.Date, command.Description, command.Plan, command.CategoryId, command.ConceptId, cancellationToken);
		return PurchaseDto.From(purchase, DateOnly.FromDateTime(_clock.Today));
	}
}
